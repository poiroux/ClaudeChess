namespace ChessApp.Models;

/// <summary>File = column (0=a … 7=h), Rank = row (0=1 … 7=8).</summary>
public readonly record struct Square(int File, int Rank)
{
    public bool IsValid => File is >= 0 and <= 7 && Rank is >= 0 and <= 7;

    public static Square operator +(Square s, (int df, int dr) delta)
        => new(s.File + delta.df, s.Rank + delta.dr);

    public override string ToString() => $"{(char)('a' + File)}{Rank + 1}";
}
