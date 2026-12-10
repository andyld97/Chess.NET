using Chess.NET.Controls.Dialogs;
using Chess.NET.Model;
using Chess.NET.Shared;
using Chess.NET.Shared.Model;
using Chess.NET.Shared.Model.Bot;
using Chess.NET.Shared.Model.GUI;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace Chess.NET.Controls
{
    /// <summary>
    /// Interaktionslogik für ChessBoard.xaml
    /// </summary>
    public partial class ChessBoard : UserControl
    {
        private readonly BoardSquare<Border>[,] _squares = new BoardSquare<Border>[8, 8];
        private readonly Game game = new Game();

        private readonly List<Image> rotatedImages = [];

        private IChessBot? opponent = null;
        private Puzzle? currentPuzzle = null;

        private bool isMirrored = false;
        private bool isPuzzle = false;
        private bool canMove = false;
        private bool isNavigationAllowed = true;
        private bool isOnline = false;
        private Shared.Model.Color? playerOnlineColor = null;

        public delegate void onMoveMadeOnline(MoveNotation moveNotation);
        public event onMoveMadeOnline? OnMoveMadeOnline;

        public Game Game => game;

        public bool IsMirrored => isMirrored;

        public ChessBoard()
        {
            InitializeComponent();
            InitializeSquares();

            Restart(null, (Shared.Model.TimeControl)Settings.Instance.LastSelectedTimeControl);
        }

        public void LoadPuzzle(Puzzle puzzle)
        {
            game.Moves.Clear();
            game.LoadPuzzle(puzzle);

            RenderChessBoard(game.Board);
            isPuzzle = true;
            currentPuzzle = puzzle;
            DisableNavigation();
        }

        #region Public Interface / Control Methods

        public void DisablePieces()
        {
            canMove = false;
        }

        public void EnablePieces()
        {
            canMove = true;
        }

        public void DisableNavigation()
        {
            isNavigationAllowed = false;
        }

        public void EnableNavigation()
        {
            isNavigationAllowed = true;
        }

        public void Reset()
        {
            game.Reset();
            ResetDrag();
            ResetOnline();

            InitializeSquares();

            rotatedImages.Clear();
            isInNavigationMode = false;
            canMove = true;

            RenderChessBoard(game.Board);
        }

        public void Restart(IChessBot? opponent, TimeControl timeControl)
        {
            Reset();

            this.opponent = opponent;

            game.StartNewGame(opponent, false, timeControl);
            game.OnGameOver += Game_OnGameOver;
            RenderChessBoard(game.Board);
        }

        public void SetOnline(Shared.Model.Color pieceColor)
        {
            isOnline = true;
            playerOnlineColor = pieceColor;
        }

        public void ResetOnline()
        {
            isOnline = false;
            playerOnlineColor = null;
            game.ResetTimeControl(true);
            ResetDrag();
        }

        public void Mirror()
        {
            isMirrored = !isMirrored; // toggle
            InitializeSquares();
            RenderChessBoard(game.Board);
        }

        #endregion

        #region Drag & Drop Pieces
        private Piece? _pieceToMove;
        private int clickCounter = 0;

        private void ResetDrag()
        {
            DraggedImage.Visibility = Visibility.Hidden;
            clickCounter = 0;
            _pieceToMove = null;
        }

        private async void Square_MouseDown(object sender, System.Windows.Input.MouseButtonEventArgs e)
        {
            if (!canMove) return;

            if (isInNavigationMode)
            {
                navigationCurrentMove = -1;
                isInNavigationMode = false;
                ResetDrag();
                RenderChessBoard(game.Board, true);
                Sound.Play(SoundType.Move);

                // TODO: Das ist noch nicht ganz so intuitiv, weil das Problem hier ist, dass man das nicht so wirklich gut mitbekommt, dass
                // jetzt der Navigationsmodus verlassen wird und das fühlt sich laggy an!
                return;
            }

            if (clickCounter > 0 && _pieceToMove != null)
            {
                // Check if the piece is still on the board (it might have been captured)
                if (!game.Board.Pieces.Any(p => p.Color == _pieceToMove.Color && p.Type == _pieceToMove.Type && p.Position == _pieceToMove.Position))
                {
                    ResetDrag();
                    RenderChessBoard(game.Board, true);
                    return;
                }
            }

            if (e.RightButton == System.Windows.Input.MouseButtonState.Pressed)
            {
                ResetDrag();
                RenderChessBoard(game.Board, true);
                return;
            }

            var square = (Border)sender;
            var image = (Image)((Grid)square.Child).Children[0];

            if (clickCounter > 0)
            {
                var destinationSquare = (Position)square.Tag;
                if (isMirrored)
                    destinationSquare = destinationSquare.Mirror();

                PieceType? promotionType = null;

                if (Settings.Instance.AutoPromoteToQueen && !isPuzzle)
                    promotionType = PieceType.Queen;
                else if (_pieceToMove?.Type == PieceType.Pawn && (destinationSquare.Rank == 1 || destinationSquare.Rank == 8) && game.IsMoveValid(_pieceToMove!, destinationSquare))
                {
                    // Promotion Dialog
                    var dialog = new PromotionDialog(Shared.Model.Color.White) { Owner = Window.GetWindow(this) };
                    dialog.ShowDialog();

                    promotionType = dialog.PromotionResult;
                }

                var pendingMove = new PendingMove(_pieceToMove!, destinationSquare, promotionType);
                bool wasMoveAccepted = game.Move(pendingMove);

                ResetDrag();
                RenderChessBoard(game.Board);

                if (!wasMoveAccepted)
                    return;
                else
                {
                    if (isOnline)
                    {
                        OnMoveMadeOnline?.Invoke(game.Moves.LastOrDefault()!);
                        return;
                    }
                }

                // Bot Move
                if (opponent != null)
                {
                    await Task.Delay(1000);

                    bool foundValidMove = false;
                    while (!foundValidMove)
                    {
                        if (game.IsGameOver)
                            return;

                        var next = opponent.Move(game);
                        if (next == null)
                            break;

                        foundValidMove = game.Move(next);
                    }
                }

                RenderChessBoard(game.Board);
            }
            else
            {
                var currentPosition = (Position)square.Tag;
                if (isMirrored)
                    currentPosition = currentPosition.Mirror();
                _pieceToMove = game.Board.GetPiece(currentPosition);

                if (_pieceToMove == null)
                {
                    ResetDrag();
                    return; // No piece to drag 
                }

                if (isOnline && playerOnlineColor != _pieceToMove.Color)
                {
                    ResetDrag();
                    return; // illegal drag
                }

                DraggedImage.Width = square.ActualWidth - 10;
                DraggedImage.Height = square.ActualHeight - 10;
                DraggedImage.Source = image.Source;
                image.Source = null;
                DraggedImage.Visibility = Visibility.Visible;

                clickCounter++;
            }
        }

        private void Square_MouseMove(object sender, System.Windows.Input.MouseEventArgs e)
        {
            var pos = e.GetPosition(DragCanvas);

            Canvas.SetLeft(DraggedImage, pos.X - 32);
            Canvas.SetTop(DraggedImage, pos.Y - 32);
        }

        #endregion

        #region Game Navigation

        private int navigationCurrentMove = -1;
        private bool isInNavigationMode = false;

        public async Task JumpToStartAsync()
        {
            if (!isNavigationAllowed)
                return;

            navigationCurrentMove = 0;
            await ShowMoveAsync();
        }

        public async Task ShowLastMoveAsync()
        {
            if (!isNavigationAllowed)
                return;

            navigationCurrentMove = game.Moves.Count;
            await ShowMoveAsync();
        }

        public async Task ShowPreviousMoveAsync()
        {
            if (!isNavigationAllowed)
                return;

            if (navigationCurrentMove == -1 || navigationCurrentMove > game.Moves.Count)
                navigationCurrentMove = game.Moves.Count;

            if (navigationCurrentMove == 0)
                return;

            int removedMoveIndex = navigationCurrentMove - 1;
            var removedMove = game.Moves[removedMoveIndex];

            navigationCurrentMove--;

            var gm = await ShowMoveAsync();

            PlayMoveSound(gm, true, removedMove);
            RenderChessBoard(gm.Board, false);
            isInNavigationMode = true;
        }

        public async Task ShowMoveAsync(int index)
        {
            if (!isNavigationAllowed)
                return;

            navigationCurrentMove = index + 1;
            await ShowMoveAsync();
        }

        private async Task<Game> ShowMoveAsync()
        {
            if (!isNavigationAllowed)
                return null!;

            rotatedImages.ForEach(p => p.RenderTransform = null);
            rotatedImages.Clear();

            Game gm = new Game();
            gm.StartNewGame(null);
            if (isPuzzle)
                gm.LoadPuzzle(currentPuzzle!);

            for (int i = 0; i < navigationCurrentMove; i++)
            {
                var move = game.Moves[i];
                gm.Move(new PendingMove(gm.Board.GetPiece(move.From)!, move.To, move.PromotionType), false);
            }

            RenderChessBoard(gm.Board, false);
            isInNavigationMode = true;
            return gm;
        }

        public async Task<bool> ShowNextMoveAsync()
        {
            if (!isNavigationAllowed)
                return false;

            if (navigationCurrentMove == -1)
                navigationCurrentMove = game.Moves.Count;

            if (navigationCurrentMove >= game.Moves.Count)
                return false;

            navigationCurrentMove++;

            var gm = await ShowMoveAsync();

            PlayMoveSound(gm, false);
            RenderChessBoard(gm.Board, false);
            isInNavigationMode = true;
            return true;
        }

        private void PlayMoveSound(Game gm, bool isPreviousMove, MoveNotation? move = null)
        {
            var lastMove = move ?? gm.Moves.LastOrDefault();

            if (gm.IsCheck(Shared.Model.Color.White) || gm.IsCheck(Shared.Model.Color.Black))
                Sound.Play(SoundType.Check);
            else if (lastMove?.IsCapture == true)
            {
                if (!isPreviousMove)
                    Sound.Play(SoundType.Capture);
                else
                    Sound.Play(SoundType.Move);
            }
            else if (lastMove?.IsCastleKingSide == true || lastMove?.IsCastleQueenSide == true)
                Sound.Play(SoundType.Castle);
            else
                Sound.Play(SoundType.Move);
        }

        #endregion

        #region Rendering

        public void RenderChessBoard(IBoard board, bool renderLastMoveSquares = true)
        {
            var lastMove = game.Moves.LastOrDefault();

            Brush lightSquareBrush = new SolidColorBrush(Settings.Instance.LightSquaresColor.ToColor());
            Brush darkSquareBrush = new SolidColorBrush(Settings.Instance.DarkSquaresColor.ToColor());
            Brush highlightBrush = new SolidColorBrush(Settings.Instance.HighlightColor.ToColor());

            for (int rank = 8; rank >= 1; rank--)
            {
                for (int file = 1; file <= 8; file++)
                {
                    var position = new Position(file, rank);
                    if (isMirrored)
                        position = position.Mirror();

                    if (_pieceToMove != null && position == _pieceToMove.Position)
                        continue;

                    Image img = (Image)(_squares[file - 1, rank - 1].Border.Child as Grid)!.Children[0];

                    var piece = board.GetPiece(position);
                    img.Source = (piece != null) ? piece.Type.ToBitmap(piece.Color, Settings.Instance.Theme) : null;

                    if (renderLastMoveSquares && (lastMove != null && (lastMove.From == position || lastMove.To == position)))
                    {
                        // Highlight last move squares  
                        _squares[file - 1, rank - 1].Border.Background = highlightBrush;
                    }
                    else
                    {
                        bool dark = (file + (isMirrored ? (9 - rank) : rank)) % 2 == 0;
                        _squares[file - 1, rank - 1].Border.Background = dark ? darkSquareBrush : lightSquareBrush;
                    }
                }
            }
        }

        public void InitializeSquares()
        {
            BoardGrid.Children.Clear();

            Brush lightSquareBrush = new SolidColorBrush(Settings.Instance.LightSquaresColor.ToColor());
            Brush darkSquareBrush = new SolidColorBrush(Settings.Instance.DarkSquaresColor.ToColor());
            Brush highlightBrush = new SolidColorBrush(Settings.Instance.HighlightColor.ToColor());

            for (int rank = 8; rank >= 1; rank--)
            {
                for (int file = 1; file <= 8; file++)
                {
                    bool dark = (file + (isMirrored ? (9 - rank) : rank)) % 2 == 0;

                    var square = new Border { Background = dark ? darkSquareBrush : lightSquareBrush };

                    if (isMirrored)
                        Grid.SetColumn(square, 8 - file);
                    else
                        Grid.SetColumn(square, file - 1);

                    Grid.SetRow(square, 8 - rank);

                    var image = new Image
                    {
                        HorizontalAlignment = System.Windows.HorizontalAlignment.Center,
                        VerticalAlignment = System.Windows.VerticalAlignment.Center,
                        Margin = new System.Windows.Thickness(10)
                    };

                    Grid grid = new Grid();
                    RenderOptions.SetBitmapScalingMode(image, BitmapScalingMode.Fant);
                    square.Child = grid;
                    grid.Children.Add(image);
                    square.Tag = new Position(file, rank);
                    square.MouseDown += Square_MouseDown;
                    square.MouseMove += Square_MouseMove;
                    BoardGrid.Children.Add(square);

                    if (Settings.Instance.ShowSquareLabels)
                    {
                        if ((!IsMirrored && file == 1) || (IsMirrored && file == 8))
                        {
                            TextBlock txtRankLabel = new TextBlock
                            {
                                Text = (IsMirrored ? 9 - rank : rank).ToString(),
                                Style = (Style)FindResource("RankLabelStyle")
                            };
                            grid.Children.Add(txtRankLabel);
                        }

                        if (rank == 1)
                        {
                            TextBlock txtFileLabel = new TextBlock
                            {
                                Text = ((char)('a' + file - 1)).ToString(),
                                Style = (Style)FindResource("FileLabelStyle")
                            };

                            grid.Children.Add(txtFileLabel);
                        }
                    }

                    _squares[file - 1, rank - 1] = new BoardSquare<Border>(file, rank, square);
                }
            }
        }

        public void Game_OnGameOver(GameResult result, Shared.Model.Color? colorWon)
        {
            if (isPuzzle)
                return;

            rotatedImages.Clear();

            Dispatcher?.Invoke(() =>
            {
                // Rotate king(s)
                if (colorWon != null && (result == GameResult.Checkmate || result == GameResult.Resign || result == GameResult.Timeout || result == GameResult.Disconnected))
                {
                    var king = game.Board.Pieces.FirstOrDefault(p => p.Type == PieceType.King && p.Color == colorWon.Value.InvertColor());
                    if (king == null)
                        return;

                    var border = FindImage(king.Position);

                    if (border != null)
                    {
                        border.RenderTransformOrigin = new Point(0.5, 0.5);
                        border.RenderTransform = new RotateTransform(180);

                        rotatedImages.Add(border);
                    }
                    return;
                }

                // Rotate both kings since its a draw
                var kingWhite = game.Board.Pieces.FirstOrDefault(p => p.Type == PieceType.King && p.Color == Shared.Model.Color.White);
                var kingBlack = game.Board.Pieces.FirstOrDefault(p => p.Type == PieceType.King && p.Color == Shared.Model.Color.Black);
                if (kingWhite == null || kingBlack == null)
                    return;

                var borderKingWite = FindImage(kingWhite.Position);

                if (borderKingWite != null)
                {
                    borderKingWite.RenderTransformOrigin = new Point(0.5, 0.5);
                    borderKingWite.RenderTransform = new RotateTransform(180);

                    rotatedImages.Add(borderKingWite);
                }

                var borderKingBlack = FindImage(kingBlack.Position);

                if (borderKingBlack != null)
                {
                    borderKingBlack.RenderTransformOrigin = new Point(0.5, 0.5);
                    borderKingBlack.RenderTransform = new RotateTransform(180);

                    rotatedImages.Add(borderKingBlack);
                }
            });
        }

        private Image? FindImage(Position p)
        {
            var search = p;
            if (IsMirrored)
                search = search.Mirror();

            var border = _squares.Cast<BoardSquare<Border>>().Select(s => s.Border).FirstOrDefault(b => b.Tag is Position pos && pos == search);

            return (border?.Child as Grid)!.Children[0] as Image;
        }
        #endregion
    }
}