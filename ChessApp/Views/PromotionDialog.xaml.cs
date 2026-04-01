using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using ChessApp.Models;

namespace ChessApp.Views;

public partial class PromotionDialog : Window
{
    private PieceType _result = PieceType.Queen;

    private PromotionDialog(Window owner, PieceColor color)
    {
        InitializeComponent();
        Owner = owner;

        // Assign the correct unicode glyph for the promoting side
        QueenButton.Content  = MakeGlyphBlock(color == PieceColor.White ? "♕" : "♛");
        RookButton.Content   = MakeGlyphBlock(color == PieceColor.White ? "♖" : "♜");
        BishopButton.Content = MakeGlyphBlock(color == PieceColor.White ? "♗" : "♝");
        KnightButton.Content = MakeGlyphBlock(color == PieceColor.White ? "♘" : "♞");
    }

    private static TextBlock MakeGlyphBlock(string glyph) => new()
    {
        Text = glyph,
        FontFamily = new FontFamily("Segoe UI Symbol"),
        FontSize = 42,
        Foreground = Brushes.White,
        HorizontalAlignment = HorizontalAlignment.Center,
        VerticalAlignment = VerticalAlignment.Center
    };

    /// <summary>
    /// Shows the promotion dialog and returns the chosen piece type.
    /// Defaults to Queen if the user closes the window without selecting.
    /// </summary>
    public static PieceType Show(Window owner, PieceColor color)
    {
        var dialog = new PromotionDialog(owner, color);
        dialog.ShowDialog();
        return dialog._result;
    }

    private void OnQueenClick(object sender, RoutedEventArgs e)
    {
        _result = PieceType.Queen;
        DialogResult = true;
    }

    private void OnRookClick(object sender, RoutedEventArgs e)
    {
        _result = PieceType.Rook;
        DialogResult = true;
    }

    private void OnBishopClick(object sender, RoutedEventArgs e)
    {
        _result = PieceType.Bishop;
        DialogResult = true;
    }

    private void OnKnightClick(object sender, RoutedEventArgs e)
    {
        _result = PieceType.Knight;
        DialogResult = true;
    }
}
