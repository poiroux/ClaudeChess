namespace ChessApp.Models;

public class Piece
{
    public PieceType Type { get; set; }
    public PieceColor Color { get; set; }
    public bool HasMoved { get; set; }

    public Piece(PieceType type, PieceColor color)
    {
        Type = type;
        Color = color;
        HasMoved = false;
    }

    public Piece Clone() => new(Type, Color) { HasMoved = HasMoved };

    public string Glyph => (Color, Type) switch
    {
        (PieceColor.White, PieceType.King)   => "♔",
        (PieceColor.White, PieceType.Queen)  => "♕",
        (PieceColor.White, PieceType.Rook)   => "♖",
        (PieceColor.White, PieceType.Bishop) => "♗",
        (PieceColor.White, PieceType.Knight) => "♘",
        (PieceColor.White, PieceType.Pawn)   => "♙",
        (PieceColor.Black, PieceType.King)   => "♚",
        (PieceColor.Black, PieceType.Queen)  => "♛",
        (PieceColor.Black, PieceType.Rook)   => "♜",
        (PieceColor.Black, PieceType.Bishop) => "♝",
        (PieceColor.Black, PieceType.Knight) => "♞",
        (PieceColor.Black, PieceType.Pawn)   => "♟",
        _ => "?"
    };
}
