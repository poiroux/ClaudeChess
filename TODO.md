# ClaudeChess — TODO

## MVP (v1.0)
- [x] Project scaffold (WPF, MVVM)
- [x] README
- [x] Git repository initialized
- [x] Piece & Board models
- [x] Move generation (all pieces)
- [x] Check detection
- [x] Checkmate & stalemate detection
- [x] Castling (kingside & queenside)
- [x] En passant
- [x] Pawn promotion (auto-queen)
- [x] WPF board UI (8×8 grid, Unicode piece glyphs)
- [x] Click-to-move with legal-move highlighting
- [x] Move history panel
- [x] Status bar (turn / check / game over)
- [x] New Game button

## v1.1 — Quality of Life
- [x] Promotion dialog (choose piece)
- [x] Undo last move
- [ ] Save / load game (PGN format)
- [x] Flip board button
- [ ] Sound effects

## v1.2 — AI Opponent
- [ ] Basic minimax engine (depth 3)
- [ ] Alpha-beta pruning
- [ ] Difficulty selector (Easy / Medium / Hard)

## v1.3 — Analysis & Training
- [ ] Move timer / clock (blitz / rapid / classical modes)
- [ ] Highlight last move on the board
- [ ] Show captured pieces panel
- [ ] Draw offers (50-move rule, threefold repetition detection)
- [ ] FEN import/export

## v2.0 — Polish
- [ ] Custom piece themes (SVG)
- [ ] Board color themes
- [ ] Animated piece movement
- [ ] Keyboard navigation (arrow keys for move history)
- [ ] Accessibility: screen-reader friendly board announcements

## v2.1 — AI Improvements
- [ ] Opening book (ECO codes)
- [ ] Iterative deepening with time control
- [ ] Transposition table (Zobrist hashing)
- [ ] Quiescence search to avoid horizon effect
- [ ] Stockfish integration via UCI protocol

## v3.0 — Multiplayer & Social
- [ ] Online play (SignalR hub)
- [ ] Matchmaking lobby
- [ ] ELO rating system
- [ ] Spectator mode
- [ ] Game analysis with engine evaluation bar
- [ ] Puzzle / tactics trainer mode
