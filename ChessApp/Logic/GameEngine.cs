using ChessApp.Models;

namespace ChessApp.Logic;

public class GameEngine
{
    private readonly Stack<GameState> _undoStack = new();

    public GameState State { get; private set; } = new();

    public bool CanUndo => _undoStack.Count > 0;

    public event Action? StateChanged;

    public void NewGame()
    {
        _undoStack.Clear();
        State = new GameState();
        StateChanged?.Invoke();
    }

    /// <summary>
    /// Attempts to apply a move. Returns true if the move was legal and applied.
    /// </summary>
    public bool TryApplyMove(Move move)
    {
        var legalMoves = MoveGenerator.GetLegalMoves(State, move.From);
        var legal = legalMoves.FirstOrDefault(m =>
            m.To == move.To &&
            (m.PromotionPiece == move.PromotionPiece ||
             (m.PromotionPiece == PieceType.Queen && move.PromotionPiece == null)));

        if (legal == null) return false;

        // Snapshot state before the move so it can be undone
        _undoStack.Push(State.Clone());

        var notation = BuildNotation(legal);
        MoveGenerator.ApplyMove(State, legal);
        State.MoveHistory.Add(notation);
        UpdateStatus();
        StateChanged?.Invoke();
        return true;
    }

    /// <summary>
    /// Reverts the last applied move by restoring the previous game state.
    /// </summary>
    public void Undo()
    {
        if (_undoStack.Count == 0) return;
        State = _undoStack.Pop();
        StateChanged?.Invoke();
    }

    public List<Move> GetLegalMovesFor(Square from) => MoveGenerator.GetLegalMoves(State, from);

    private void UpdateStatus()
    {
        var inCheck = MoveGenerator.IsInCheck(State.Board, State.CurrentTurn);
        var hasMove = MoveGenerator.HasAnyLegalMove(State, State.CurrentTurn);

        State.Status = (inCheck, hasMove) switch
        {
            (true,  false) => GameStatus.Checkmate,
            (false, false) => GameStatus.Stalemate,
            (true,  true)  => GameStatus.Check,
            _              => GameStatus.InProgress
        };
    }

    private string BuildNotation(Move move)
    {
        var piece = State.Board[move.From]!;
        if (move.IsCastleKingside)  return "O-O";
        if (move.IsCastleQueenside) return "O-O-O";

        var prefix = piece.Type == PieceType.Pawn
            ? (State.Board[move.To] != null || move.IsEnPassant ? $"{(char)('a' + move.From.File)}" : "")
            : piece.Type.ToString()[0].ToString();

        var capture = (State.Board[move.To] != null || move.IsEnPassant) ? "x" : "";
        var promo   = move.PromotionPiece.HasValue ? $"={move.PromotionPiece.Value.ToString()[0]}" : "";
        return $"{prefix}{capture}{move.To}{promo}";
    }
}
