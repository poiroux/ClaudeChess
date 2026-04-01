# ChessApp

A desktop chess game built with C# and WPF (.NET 10).

## Features

- Full chess rules implementation (all piece movements, castling, en passant, promotion)
- Check, checkmate, and stalemate detection
- Move highlighting (legal moves shown on selection)
- Turn-based play (White vs Black, same machine)
- Move history panel
- New game / resign controls

## Architecture

The project follows the **MVVM** pattern:

```
ChessApp/
├── Models/          # Domain objects: Piece, Board, Move, GameState
├── Logic/           # Chess rules: MoveGenerator, GameEngine
├── ViewModels/      # MainViewModel (INotifyPropertyChanged)
├── MainWindow.xaml  # WPF view (data-bound to ViewModel)
└── App.xaml         # Application entry point
```

## Requirements

- Windows 10/11
- [.NET 10 SDK](https://dotnet.microsoft.com/download) (or .NET 9)

## Build & Run

```bash
cd ChessApp
dotnet build
dotnet run
```

Or open `ChessApp.sln` in Visual Studio 2022+ and press **F5**.

## How to Play

1. Click a piece to select it — legal destination squares are highlighted in green.
2. Click a highlighted square to move.
3. Pawn promotion automatically promotes to Queen.
4. The status bar shows whose turn it is and game outcome.

## License

MIT
