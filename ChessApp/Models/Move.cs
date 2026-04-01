namespace ChessApp.Models;

public class Move
{
    public Square From { get; }
    public Square To { get; }
    public bool IsCastleKingside { get; init; }
    public bool IsCastleQueenside { get; init; }
    public bool IsEnPassant { get; init; }
    public PieceType? PromotionPiece { get; init; }

    public Move(Square from, Square to)
    {
        From = from;
        To = to;
    }

    public override string ToString()
    {
        var promo = PromotionPiece.HasValue ? $"={PromotionPiece}" : string.Empty;
        return $"{From}{To}{promo}";
    }
}
