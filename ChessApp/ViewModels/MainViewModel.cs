using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using ChessApp.Logic;
using ChessApp.Models;

namespace ChessApp.ViewModels;

public class MainViewModel : INotifyPropertyChanged
{
    private readonly GameEngine _engine = new();
    private SquareViewModel? _selectedSquare;
    private List<Move> _legalMoves = [];
    private Move? _lastMove;

    // Board is displayed rank 8 → 1 (top to bottom), file a → h (left to right)
    public ObservableCollection<SquareViewModel> Squares { get; } = [];
    public ObservableCollection<string> MoveHistory { get; } = [];

    public ICommand SquareClickCommand { get; }
    public ICommand NewGameCommand { get; }

    private string _statusText = "White to move";
    public string StatusText
    {
        get => _statusText;
        set { _statusText = value; OnPropertyChanged(); }
    }

    public MainViewModel()
    {
        SquareClickCommand = new RelayCommand<SquareViewModel>(OnSquareClick);
        NewGameCommand     = new RelayCommand(OnNewGame);

        _engine.StateChanged += Refresh;
        BuildSquares();
        Refresh();
    }

    private void BuildSquares()
    {
        for (var rank = 7; rank >= 0; rank--)
            for (var file = 0; file < 8; file++)
                Squares.Add(new SquareViewModel(new Square(file, rank)));
    }

    private SquareViewModel Sq(Square s) => Squares.First(sq => sq.Square == s);

    private void Refresh()
    {
        var board = _engine.State.Board;

        foreach (var sq in Squares)
        {
            sq.Piece       = board[sq.Square];
            sq.IsSelected  = false;
            sq.IsLegalTarget = false;
            sq.IsLastMove  = _lastMove != null && (sq.Square == _lastMove.From || sq.Square == _lastMove.To);
        }

        MoveHistory.Clear();
        var history = _engine.State.MoveHistory;
        for (var i = 0; i < history.Count; i += 2)
        {
            var move = $"{i / 2 + 1}. {history[i]}";
            if (i + 1 < history.Count) move += $"  {history[i + 1]}";
            MoveHistory.Add(move);
        }

        StatusText = _engine.State.Status switch
        {
            GameStatus.Checkmate  => $"{Opponent(_engine.State.CurrentTurn)} wins by checkmate!",
            GameStatus.Stalemate  => "Draw by stalemate.",
            GameStatus.Check      => $"{_engine.State.CurrentTurn} is in check!",
            GameStatus.InProgress => $"{_engine.State.CurrentTurn} to move",
            _ => ""
        };
    }

    private void OnSquareClick(SquareViewModel? vm)
    {
        if (vm == null) return;
        if (_engine.State.Status is GameStatus.Checkmate or GameStatus.Stalemate) return;

        if (_selectedSquare == null)
        {
            // Select a piece of the current player
            var piece = _engine.State.Board[vm.Square];
            if (piece?.Color != _engine.State.CurrentTurn) return;

            _legalMoves = _engine.GetLegalMovesFor(vm.Square);
            if (_legalMoves.Count == 0) return;

            _selectedSquare = vm;
            vm.IsSelected = true;
            foreach (var m in _legalMoves)
                Sq(m.To).IsLegalTarget = true;
        }
        else
        {
            // Attempt to move
            var move = _legalMoves.FirstOrDefault(m => m.To == vm.Square);
            if (move != null)
            {
                _lastMove = move;
                _engine.TryApplyMove(move);
            }
            else
            {
                // Re-select if clicking own piece
                ClearSelection();
                var piece = _engine.State.Board[vm.Square];
                if (piece?.Color == _engine.State.CurrentTurn)
                {
                    _legalMoves = _engine.GetLegalMovesFor(vm.Square);
                    if (_legalMoves.Count > 0)
                    {
                        _selectedSquare = vm;
                        vm.IsSelected = true;
                        foreach (var m in _legalMoves)
                            Sq(m.To).IsLegalTarget = true;
                    }
                }
            }
        }
    }

    private void ClearSelection()
    {
        if (_selectedSquare != null)
        {
            _selectedSquare.IsSelected = false;
            _selectedSquare = null;
        }
        foreach (var sq in Squares)
            sq.IsLegalTarget = false;
        _legalMoves = [];
    }

    private void OnNewGame()
    {
        _selectedSquare = null;
        _legalMoves = [];
        _lastMove = null;
        _engine.NewGame();
    }

    private static PieceColor Opponent(PieceColor c)
        => c == PieceColor.White ? PieceColor.Black : PieceColor.White;

    public event PropertyChangedEventHandler? PropertyChanged;
    private void OnPropertyChanged([CallerMemberName] string? name = null)
        => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
}
