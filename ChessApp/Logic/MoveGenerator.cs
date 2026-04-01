using ChessApp.Models;

namespace ChessApp.Logic;

public static class MoveGenerator
{
    /// <summary>Returns all pseudo-legal moves for the piece at <paramref name="from"/>.</summary>
    public static IEnumerable<Move> GetPseudoLegalMoves(GameState state, Square from)
    {
        var piece = state.Board[from];
        if (piece == null) yield break;

        foreach (var move in piece.Type switch
        {
            PieceType.Pawn   => PawnMoves(state, from, piece),
            PieceType.Knight => KnightMoves(state, from, piece),
            PieceType.Bishop => SlidingMoves(state, from, piece, BishopDirections),
            PieceType.Rook   => SlidingMoves(state, from, piece, RookDirections),
            PieceType.Queen  => SlidingMoves(state, from, piece, QueenDirections),
            PieceType.King   => KingMoves(state, from, piece),
            _ => []
        })
            yield return move;
    }

    /// <summary>Returns only the fully legal moves (no leaving own king in check).</summary>
    public static List<Move> GetLegalMoves(GameState state, Square from)
    {
        var result = new List<Move>();
        foreach (var move in GetPseudoLegalMoves(state, from))
        {
            var sim = state.Clone();
            ApplyMove(sim, move);
            if (!IsInCheck(sim.Board, state.CurrentTurn))
                result.Add(move);
        }
        return result;
    }

    public static bool HasAnyLegalMove(GameState state, PieceColor color)
    {
        for (var f = 0; f < 8; f++)
            for (var r = 0; r < 8; r++)
            {
                var sq = new Square(f, r);
                if (state.Board[sq]?.Color == color && GetLegalMoves(state, sq).Count > 0)
                    return true;
            }
        return false;
    }

    public static bool IsInCheck(Board board, PieceColor color)
    {
        var kingSquare = board.FindKing(color);
        return IsSquareAttackedBy(board, kingSquare, Opponent(color));
    }

    // ── Apply a move to a cloned state (used for legality checks) ──────────

    public static void ApplyMove(GameState state, Move move)
    {
        var board = state.Board;
        var piece = board[move.From]!;
        Square? newEp = null;

        if (move.IsEnPassant)
        {
            var capturedRank = piece.Color == PieceColor.White ? move.To.Rank - 1 : move.To.Rank + 1;
            board[move.To.File, capturedRank] = null;
        }

        if (move.IsCastleKingside)
        {
            var rookFrom = new Square(7, move.From.Rank);
            var rookTo   = new Square(5, move.From.Rank);
            board[rookTo] = board[rookFrom];
            board[rookFrom] = null;
            board[rookTo]!.HasMoved = true;
        }
        else if (move.IsCastleQueenside)
        {
            var rookFrom = new Square(0, move.From.Rank);
            var rookTo   = new Square(3, move.From.Rank);
            board[rookTo] = board[rookFrom];
            board[rookFrom] = null;
            board[rookTo]!.HasMoved = true;
        }

        // Double pawn push → set en passant target
        if (piece.Type == PieceType.Pawn && Math.Abs(move.To.Rank - move.From.Rank) == 2)
            newEp = new Square(move.From.File, (move.From.Rank + move.To.Rank) / 2);

        board[move.To] = piece;
        board[move.From] = null;
        piece.HasMoved = true;

        // Promotion
        if (move.PromotionPiece.HasValue)
            piece.Type = move.PromotionPiece.Value;

        state.EnPassantTarget = newEp;
        state.CurrentTurn = Opponent(state.CurrentTurn);
    }

    // ── Piece-specific generators ──────────────────────────────────────────

    private static IEnumerable<Move> PawnMoves(GameState state, Square from, Piece piece)
    {
        var dir    = piece.Color == PieceColor.White ? 1 : -1;
        var board  = state.Board;
        var startR = piece.Color == PieceColor.White ? 1 : 6;
        var promoR = piece.Color == PieceColor.White ? 7 : 0;

        // Single push
        var one = from + (0, dir);
        if (one.IsValid && board[one] == null)
        {
            foreach (var m in PawnMovesWithPromo(from, one, one.Rank == promoR)) yield return m;

            // Double push from start rank
            var two = from + (0, dir * 2);
            if (from.Rank == startR && two.IsValid && board[two] == null)
                yield return new Move(from, two);
        }

        // Captures
        foreach (var df in new[] { -1, 1 })
        {
            var cap = from + (df, dir);
            if (!cap.IsValid) continue;

            if (board[cap]?.Color == Opponent(piece.Color))
            {
                foreach (var m in PawnMovesWithPromo(from, cap, cap.Rank == promoR)) yield return m;
            }
            else if (state.EnPassantTarget == cap)
            {
                yield return new Move(from, cap) { IsEnPassant = true };
            }
        }
    }

    private static IEnumerable<Move> PawnMovesWithPromo(Square from, Square to, bool isPromo)
    {
        if (!isPromo)
        {
            yield return new Move(from, to);
            yield break;
        }
        yield return new Move(from, to) { PromotionPiece = PieceType.Queen };
        yield return new Move(from, to) { PromotionPiece = PieceType.Rook };
        yield return new Move(from, to) { PromotionPiece = PieceType.Bishop };
        yield return new Move(from, to) { PromotionPiece = PieceType.Knight };
    }

    private static IEnumerable<Move> KnightMoves(GameState state, Square from, Piece piece)
    {
        (int, int)[] deltas = [(1,2),(2,1),(2,-1),(1,-2),(-1,-2),(-2,-1),(-2,1),(-1,2)];
        foreach (var d in deltas)
        {
            var to = from + d;
            if (to.IsValid && state.Board[to]?.Color != piece.Color)
                yield return new Move(from, to);
        }
    }

    private static readonly (int, int)[] BishopDirections = [(1,1),(1,-1),(-1,1),(-1,-1)];
    private static readonly (int, int)[] RookDirections   = [(1,0),(-1,0),(0,1),(0,-1)];
    private static readonly (int, int)[] QueenDirections  = [(1,1),(1,-1),(-1,1),(-1,-1),(1,0),(-1,0),(0,1),(0,-1)];

    private static IEnumerable<Move> SlidingMoves(GameState state, Square from, Piece piece, (int,int)[] dirs)
    {
        foreach (var d in dirs)
        {
            var cur = from + d;
            while (cur.IsValid)
            {
                var target = state.Board[cur];
                if (target == null)
                {
                    yield return new Move(from, cur);
                }
                else
                {
                    if (target.Color != piece.Color)
                        yield return new Move(from, cur);
                    break;
                }
                cur = cur + d;
            }
        }
    }

    private static IEnumerable<Move> KingMoves(GameState state, Square from, Piece piece)
    {
        (int, int)[] deltas = [(1,1),(1,0),(1,-1),(0,1),(0,-1),(-1,1),(-1,0),(-1,-1)];
        foreach (var d in deltas)
        {
            var to = from + d;
            if (to.IsValid && state.Board[to]?.Color != piece.Color)
                yield return new Move(from, to);
        }

        // Castling
        if (!piece.HasMoved)
        {
            var rank = from.Rank;
            var opp  = Opponent(piece.Color);

            // Kingside
            var kRook = state.Board[7, rank];
            if (kRook?.Type == PieceType.Rook && !kRook.HasMoved &&
                state.Board[5, rank] == null && state.Board[6, rank] == null &&
                !IsSquareAttackedBy(state.Board, from, opp) &&
                !IsSquareAttackedBy(state.Board, new Square(5, rank), opp) &&
                !IsSquareAttackedBy(state.Board, new Square(6, rank), opp))
            {
                yield return new Move(from, new Square(6, rank)) { IsCastleKingside = true };
            }

            // Queenside
            var qRook = state.Board[0, rank];
            if (qRook?.Type == PieceType.Rook && !qRook.HasMoved &&
                state.Board[1, rank] == null && state.Board[2, rank] == null && state.Board[3, rank] == null &&
                !IsSquareAttackedBy(state.Board, from, opp) &&
                !IsSquareAttackedBy(state.Board, new Square(3, rank), opp) &&
                !IsSquareAttackedBy(state.Board, new Square(2, rank), opp))
            {
                yield return new Move(from, new Square(2, rank)) { IsCastleQueenside = true };
            }
        }
    }

    // ── Attack detection ──────────────────────────────────────────────────

    private static bool IsSquareAttackedBy(Board board, Square target, PieceColor attacker)
    {
        for (var f = 0; f < 8; f++)
            for (var r = 0; r < 8; r++)
            {
                var p = board[f, r];
                if (p?.Color != attacker) continue;
                if (CanAttack(board, new Square(f, r), p, target))
                    return true;
            }
        return false;
    }

    private static bool CanAttack(Board board, Square from, Piece piece, Square target)
    {
        var df = target.File - from.File;
        var dr = target.Rank - from.Rank;

        return piece.Type switch
        {
            PieceType.Pawn => piece.Color == PieceColor.White
                ? dr == 1  && Math.Abs(df) == 1
                : dr == -1 && Math.Abs(df) == 1,

            PieceType.Knight =>
                (Math.Abs(df) == 2 && Math.Abs(dr) == 1) ||
                (Math.Abs(df) == 1 && Math.Abs(dr) == 2),

            PieceType.Bishop =>
                Math.Abs(df) == Math.Abs(dr) && IsClearDiagonal(board, from, target),

            PieceType.Rook =>
                (df == 0 || dr == 0) && IsClearLine(board, from, target),

            PieceType.Queen =>
                (Math.Abs(df) == Math.Abs(dr) && IsClearDiagonal(board, from, target)) ||
                ((df == 0 || dr == 0) && IsClearLine(board, from, target)),

            PieceType.King =>
                Math.Abs(df) <= 1 && Math.Abs(dr) <= 1,

            _ => false
        };
    }

    private static bool IsClearDiagonal(Board board, Square from, Square to)
    {
        var sf = Math.Sign(to.File - from.File);
        var sr = Math.Sign(to.Rank - from.Rank);
        var cur = from + (sf, sr);
        while (cur != to)
        {
            if (board[cur] != null) return false;
            cur = cur + (sf, sr);
        }
        return true;
    }

    private static bool IsClearLine(Board board, Square from, Square to)
    {
        var sf = Math.Sign(to.File - from.File);
        var sr = Math.Sign(to.Rank - from.Rank);
        var cur = from + (sf, sr);
        while (cur != to)
        {
            if (board[cur] != null) return false;
            cur = cur + (sf, sr);
        }
        return true;
    }

    public static PieceColor Opponent(PieceColor c)
        => c == PieceColor.White ? PieceColor.Black : PieceColor.White;
}
