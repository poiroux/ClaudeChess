namespace ChessApp.Models;

public class GameState
{
    public Board Board { get; private set; }
    public PieceColor CurrentTurn { get; set; }
    public GameStatus Status { get; set; }
    public Square? EnPassantTarget { get; set; }   // square behind the pawn that just double-pushed
    public List<string> MoveHistory { get; } = [];

    public GameState()
    {
        Board = Board.CreateInitial();
        CurrentTurn = PieceColor.White;
        Status = GameStatus.InProgress;
    }

    private GameState(Board board, PieceColor turn, Square? ep)
    {
        Board = board;
        CurrentTurn = turn;
        EnPassantTarget = ep;
        Status = GameStatus.InProgress;
    }

    /// <summary>Returns a deep clone suitable for move-simulation.</summary>
    public GameState Clone() => new(Board.Clone(), CurrentTurn, EnPassantTarget);
}
