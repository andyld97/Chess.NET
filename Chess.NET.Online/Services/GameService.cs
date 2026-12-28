using System.Collections.Concurrent;
using Chess.NET.Shared.Model;
using Chess.NET.Shared.Model.Online;
using Microsoft.AspNetCore.SignalR;
using Microsoft.Extensions.FileSystemGlobbing;

namespace Chess.NET.Online.Services
{
    public interface IGameService
    {
        Task StartMatchAsync(Match match);

        Match? GetMatch(string matchId);

        Match? GetMatchByClientId(string clientId);

        Task OfferDrawAsync(string matchId, string clientId);

        Task AcceptDrawAsync(string matchId, string clientId);

        Task DeclineDrawAsync(string matchId, string clientId);

        Task EndMatchAsync(string matchId, GameResult matchResult, Color? color, bool wait = true);
    }

    public class GameService : IGameService
    {
        private readonly ILogger<GameService> _logger;
        private readonly IHubContext<GameHub> _hub;
        private readonly ConcurrentDictionary<string, Match> matches = new();
        private readonly IWebhookQueue _webhookQueue;

        public GameService(ILogger<GameService> logger, IHubContext<GameHub> hub, IWebhookQueue webhookQueue)
        {
            _logger = logger;
            _hub = hub;
            _webhookQueue = webhookQueue;
        }

        public Match? GetMatch(string matchId)
        {
            return matches.TryGetValue(matchId, out var match) ? match : null;
        }

        public Match? GetMatchByClientId(string clientId)
        {
            return matches.Values.FirstOrDefault(p => p.ClientBlack.ClientID == clientId || p.ClientWhite.ClientID == clientId);
        }

        public async Task StartMatchAsync(Match match)
        {
            await match.MatchSemaphore.WaitAsync();

            try
            {
                var game = new Game();
                game.StartNewGame(null, false, match.TimeControl);
                game.OnMovedPiece += async delegate (MoveNotation move)
                {
                    // Notify clients
                    await _hub.Clients.Users([match.ClientWhite.ClientID, match.ClientBlack.ClientID]).SendAsync("MoveMade", new MoveMade() { Move = move.FormatMove(false, false), Color = move.Piece.Color });
                };
                game.OnGameOver += async delegate (GameResult result, Color? colorWon)
                {
                    try
                    {
                        await EndMatchAsync(match.MatchId, result, colorWon);
                    }
                    catch (Exception ex)
                    {
                        _logger.LogError(ex, "Failed to end match {MatchId} after game over.", match.MatchId);
                    }
                };

                game.OnUpdatePlayerTime += async delegate (TimeSpan playerWhiteTime, TimeSpan playerBlackTime)
                {
                    if (!await match.MatchSemaphore.WaitAsync(0))
                        return;

                    try
                    {
                        if (GetMatch(match.MatchId) == match)
                            await _hub.Clients.Users([match.ClientWhite.ClientID, match.ClientBlack.ClientID]).SendAsync("UpdatePlayerTime", new MatchTimeUpdate() { PlayerWhiteTime = playerWhiteTime, PlayerBlackTime = playerBlackTime });
                    }
                    finally
                    {
                        match.MatchSemaphore.Release();
                    }
                };

                match.Game = game;
                if (!matches.TryAdd(match.MatchId, match))
                    throw new InvalidOperationException($"A match with ID '{match.MatchId}' already exists.");
            }
            finally
            {
                match.MatchSemaphore.Release();
            }
        }

        public async Task EndMatchAsync(string matchId, GameResult matchResult, Color? color, bool wait = true)
        {
            var match = GetMatch(matchId);
            if (match == null)
                return;

            if (wait)
                await match.MatchSemaphore.WaitAsync();

            try
            {
                if (!matches.TryRemove(matchId, out var activeMatch) || activeMatch != match)
                    return;

                match.Game.EndGame();

                string matchLog = $"[{match.ClientWhite.PlayerName} vs {match.ClientBlack.PlayerName}] ended: ";
                if (matchResult == GameResult.Stalemate)
                    matchLog += "Stalemate (Remis)";
                else if (matchResult == GameResult.DrawAgreed)
                    matchLog += "Draw by agreement (Remis)";
                else
                {
                    string playerName = string.Empty;
                    if (color == Color.Black)
                        playerName = match.ClientBlack.PlayerName;
                    else if (color == Color.White)
                        playerName = match.ClientWhite.PlayerName;

                    matchLog += $"{playerName} [{color}] wins due to {matchResult}!";
                }

                _logger.LogInformation(matchLog);

                MatchEnd matchEnd = new MatchEnd
                {
                    ColorWins = color,
                    Result = matchResult
                };

                // Notify clients that the match has ended
                await _hub.Clients.Users([match.ClientWhite.ClientID, match.ClientBlack.ClientID]).SendAsync("GameOver", matchEnd);

                await _webhookQueue.EnqueueAsync(WebhookAPI.Webhook.LogLevel.Info, $"Game Over: {matchLog}", "Chess");
            }
            finally
            {
                if (wait)
                    match.MatchSemaphore.Release();
            }
        }

        #region Draw Offering

        public async Task OfferDrawAsync(string matchId, string clientId)
        {
            var match = GetMatch(matchId);

            if (match == null) return;

            string user;

            if (match.ClientWhite.ClientID == clientId)
                user = match.ClientBlack.ClientID;
            else
                user = match.ClientWhite.ClientID;

            match.Game.IsOnlineDrawOffered = true;
            match.Game.OnlineDrawOfferClientId = clientId;
            try
            {
                await _hub.Clients.Users([user]).SendAsync("DrawOffered");
            }
            catch
            {
                match.Game.IsOnlineDrawOffered = false;
                match.Game.OnlineDrawOfferClientId = null;
                throw;
            }
        }


        public async Task AcceptDrawAsync(string matchId, string clientId)
        {
            var match = GetMatch(matchId);

            if (match == null || !match.Game.IsOnlineDrawOffered) return;

            match.Game.IsOnlineDrawOffered = false;
            match.Game.OnlineDrawOfferClientId = null;
            await EndMatchAsync(matchId, GameResult.DrawAgreed, null, false);
        }

        public async Task DeclineDrawAsync(string matchId, string clientId)
        {
            var match = GetMatch(matchId);

            if (match == null || !match.Game.IsOnlineDrawOffered) return;

            var offerClientId = match.Game.OnlineDrawOfferClientId;
            match.Game.IsOnlineDrawOffered = false;
            match.Game.OnlineDrawOfferClientId = null;

            if (offerClientId != null)
                await _hub.Clients.Users([offerClientId]).SendAsync("DrawOfferDeclined");
        }

        #endregion
    }
}