namespace Chess.NET.Shared.Model
{
    public enum SoundType
    {
        Move,
        Capture,
        Castle,
        Check,
        Checkmate,
        Stalemate,
        PuzzleFail,
        PuzzleSolved,
        DrawOffer,
        StartGame
    }

    public enum GameResult
    {
        Checkmate,
        Stalemate,
        Resign,
        Timeout,
        FiftyMoveRule,
        ThreefoldReptition,
        Disconnected,
        InsufficentCheckmatingMaterial,
        DrawAgreed,
    }

    public enum Theme
    {
        Default = 0,
        Comic = 1,

        Sahne = 2
    }

    public enum Background
    {
        None,
        Sand,
        Abstract,
        AbstractPurple
    }

    public enum TimeControl
    {
        Bullet1,
        Blitz3,
        Blitz5,
        Rapid10,
        Rapid15,
        Classical30,
        Classical60,
    }
}
