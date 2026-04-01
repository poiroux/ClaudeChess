namespace ChessApp.Models;

public class Board
{
    private readonly Piece?[,] _squares = new Piece?[8, 8];

    public Piece? this[Square s]
    {
        get => _squares[s.File, s.Rank];
        set => _squares[s.File, s.Rank] = value;
    }

    public Piece? this[int file, int rank]
    {
        get => _squares[file, rank];
        set => _squares[file, rank] = value;
    }

    public Board Clone()
    {
        var b = new Board();
        for (var f = 0; f < 8; f++)
            for (var r = 0; r < 8; r++)
                b._squares[f, r] = _squares[f, r]?.Clone();
        return b;
    }

    public Square FindKing(PieceColor color)
    {
        for (var f = 0; f < 8; f++)
            for (var r = 0; r < 8; r++)
            {
                var p = _squares[f, r];
                if (p?.Type == PieceType.King && p.Color == color)
                    return new Square(f, r);
            }
        throw new InvalidOperationException("King not found");
    }

    public static Board CreateInitial()
    {
        var board = new Board();

        void PlaceBackRank(int rank, PieceColor color)
        {
            PieceType[] order = [PieceType.Rook, PieceType.Knight, PieceType.Bishop, PieceType.Queen,
                                  PieceType.King, PieceType.Bishop, PieceType.Knight, PieceType.Rook];
            for (var f = 0; f < 8; f++)
                board[f, rank] = new Piece(order[f], color);
        }

        PlaceBackRank(0, PieceColor.White);
        PlaceBackRank(7, PieceColor.Black);

        for (var f = 0; f < 8; f++)
        {
            board[f, 1] = new Piece(PieceType.Pawn, PieceColor.White);
            board[f, 6] = new Piece(PieceType.Pawn, PieceColor.Black);
        }

        return board;
    }
}
