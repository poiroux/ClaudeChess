using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Media;
using ChessApp.Models;

namespace ChessApp.ViewModels;

public class SquareViewModel : INotifyPropertyChanged
{
    private bool _isSelected;
    private bool _isLegalTarget;
    private bool _isLastMove;
    private Piece? _piece;

    public Square Square { get; }

    public Piece? Piece
    {
        get => _piece;
        set { _piece = value; OnPropertyChanged(); OnPropertyChanged(nameof(Glyph)); }
    }

    public string Glyph => _piece?.Glyph ?? string.Empty;

    public bool IsSelected
    {
        get => _isSelected;
        set { _isSelected = value; OnPropertyChanged(); OnPropertyChanged(nameof(Background)); }
    }

    public bool IsLegalTarget
    {
        get => _isLegalTarget;
        set { _isLegalTarget = value; OnPropertyChanged(); OnPropertyChanged(nameof(Background)); }
    }

    public bool IsLastMove
    {
        get => _isLastMove;
        set { _isLastMove = value; OnPropertyChanged(); OnPropertyChanged(nameof(Background)); }
    }

    public Brush Background
    {
        get
        {
            if (_isSelected)    return new SolidColorBrush(Color.FromRgb(246, 246, 105));
            if (_isLegalTarget) return new SolidColorBrush(Color.FromRgb(130, 195, 90));
            if (_isLastMove)    return new SolidColorBrush(Color.FromRgb(205, 210, 106));

            bool isLight = (Square.File + Square.Rank) % 2 != 0;
            return isLight
                ? new SolidColorBrush(Color.FromRgb(240, 217, 181))
                : new SolidColorBrush(Color.FromRgb(181, 136, 99));
        }
    }

    public SquareViewModel(Square square)
    {
        Square = square;
    }

    public event PropertyChangedEventHandler? PropertyChanged;
    private void OnPropertyChanged([CallerMemberName] string? name = null)
        => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
}
