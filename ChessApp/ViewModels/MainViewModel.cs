using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Input;
using ChessApp.Logic;
using ChessApp.Models;
using ChessApp.Views;

namespace ChessApp.ViewModels;

public class MainViewModel : INotifyPropertyChanged
{
    private readonly GameEngine _engine = new();
    private SquareViewModel? _selectedSquare;
    private List<Move> _legalMoves = [];
    private Move? _lastMove;
    private readonly Stack<Move?> _lastMoveHistory = new();
    private bool _isFlipped = false;

    // Board squares — order determined by BuildSquares() orientation
    public ObservableCollection<SquareViewModel> Squares { get; } = [];
    public ObservableCollection<string> MoveHistory { get; } = [];

    public ICommand SquareClickCommand { get; }
    public ICommand NewGameCommand { get; }
    public ICommand UndoCommand { get; }
    public ICommand FlipBoardCommand { get; }

    private string _statusText = "White to move";
    public string StatusText
    {
        get => _statusText;
        set { _statusText = value; OnPropertyChanged(); }
    }

    public bool CanUndo => _engine.CanUndo;

    public MainViewModel()
    {
        SquareClickCommand = new RelayCommand<SquareViewModel>(OnSquareClick);
        NewGameCommand     = new RelayCommand(OnNewGame);
        UndoCommand        = new RelayCommand(OnUndo, () => _engine.CanUndo);
        FlipBoardCommand   = new RelayCommand(OnFlipBoard);

        _engine.StateChanged += Refresh;
        BuildSquares();
        Refresh();
    }

    private void BuildSquares()
    {
        if (_isFlipped)
        {
            // Black's perspective: rank 0→7 (rank 1 at top), file 7→0 (h-file at left)
            for (var rank = 0; rank < 8; rank++)
                for (var file = 7; file >= 0; file--)
                    Squares.Add(new SquareViewModel(new Square(file, rank)));
        }
        else
        {
            // White's perspective: rank 7→0 (rank 8 at top), file 0→7 (a-file at left)
            for (var rank = 7; rank >= 0; rank--)
                for (var file = 0; file < 8; file++)
                    Squares.Add(new SquareViewModel(new Square(file, rank)));
        }
    }

    private SquareViewModel Sq(Square s) => Squares.First(sq => sq.Square == s);

    private void Refresh()
    {
        var board = _engine.State.Board;

        foreach (var sq in Squares)
        {
            sq.Piece         = board[sq.Square];
            sq.IsSelected    = false;
            sq.IsLegalTarget = false;
            sq.IsLastMove    = _lastMove != null && (sq.Square == _lastMove.From || sq.Square == _lastMove.To);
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

        OnPropertyChanged(nameof(CanUndo));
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
            var candidateMoves = _legalMoves.Where(m => m.To == vm.Square).ToList();
            if (candidateMoves.Count > 0)
            {
                Move move;

                // Detect promotion: any candidate has a PromotionPiece value
                if (candidateMoves.Any(m => m.PromotionPiece.HasValue))
                {
                    var chosen = PromotionDialog.Show(Application.Current.MainWindow!, _engine.State.CurrentTurn);
                    move = candidateMoves.First(m => m.PromotionPiece == chosen);
                }
                else
                {
                    move = candidateMoves[0];
                }

                ClearSelection();
                _lastMoveHistory.Push(_lastMove);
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
        _lastMoveHistory.Clear();
        _engine.NewGame();
    }

    private void OnUndo()
    {
        if (!_engine.CanUndo) return;
        ClearSelection();
        _lastMove = _lastMoveHistory.Count > 0 ? _lastMoveHistory.Pop() : null;
        _engine.Undo();
    }

    private void OnFlipBoard()
    {
        _isFlipped = !_isFlipped;
        Squares.Clear();
        BuildSquares();
        Refresh();
    }

    private static PieceColor Opponent(PieceColor c)
        => c == PieceColor.White ? PieceColor.Black : PieceColor.White;

    public event PropertyChangedEventHandler? PropertyChanged;
    private void OnPropertyChanged([CallerMemberName] string? name = null)
        => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
}
