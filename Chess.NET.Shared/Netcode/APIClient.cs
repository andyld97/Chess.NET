using Chess.NET.Shared.Model.Online;
using System.Net.Http;
using System.Text;
using System.Text.Json;

namespace Chess.NET.Shared.Netcode
{
    public static class APIClient
    {
        private static readonly HttpClient httpClient = new HttpClient();  

        public static async Task JoinQueueAsync(Client client)
        {
            var content = new StringContent(JsonSerializer.Serialize(client), Encoding.UTF8, "application/json");
            var response = await httpClient.PostAsync($"{Consts.SERVER_URL}/Queue/Join", content);
            response.EnsureSuccessStatusCode();
        }

        public static async Task LeaveQueueAsync(Client client)
        {
            var content = new StringContent(JsonSerializer.Serialize(client), Encoding.UTF8, "application/json");
            var response = await httpClient.PostAsync($"{Consts.SERVER_URL}/Queue/Leave", content);
            response.EnsureSuccessStatusCode();
        }

        public static async Task MakeMoveAsync(string matchId, string move)
        {
            var content = new StringContent(JsonSerializer.Serialize(move), Encoding.UTF8, "application/json");
            var response = await httpClient.PostAsync($"{Consts.SERVER_URL}/Game/{matchId}/{SignalRClient.CLIENT_ID}/MakeMove", content);
            response.EnsureSuccessStatusCode();
        }

        public static async Task ResignAsync(string matchId)
        {
            var response = await httpClient.PostAsync($"{Consts.SERVER_URL}/Game/{matchId}/{SignalRClient.CLIENT_ID}/Resign", new StringContent(""));
            response.EnsureSuccessStatusCode();
        }

        public static async Task OfferDrawAsync(string matchId)
        {
            var response = await httpClient.PostAsync($"{Consts.SERVER_URL}/Game/{matchId}/{SignalRClient.CLIENT_ID}/OfferDraw", new StringContent(""));
            response.EnsureSuccessStatusCode();
        }

        public static async Task AcceptDrawAsync(string matchId)
        {
            var response = await httpClient.PostAsync($"{Consts.SERVER_URL}/Game/{matchId}/{SignalRClient.CLIENT_ID}/AcceptDraw", new StringContent(""));
            response.EnsureSuccessStatusCode();
        }

        public static async Task DeclineDrawAsync(string matchId)
        {
            var response = await httpClient.PostAsync($"{Consts.SERVER_URL}/Game/{matchId}/{SignalRClient.CLIENT_ID}/DeclineDraw", new StringContent(""));
            response.EnsureSuccessStatusCode();
        }
    }
}
