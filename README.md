# Chess.NET

**Chess.NET** is a modern chess game in **C# / .NET 10**, built completely from scratch.  
It includes (almost) full game rules, custom bot logic, and even the ability to **play against Stockfish** via UCI or even online against other players!

<a href="https://apps.microsoft.com/detail/9pfhww5dh8wg" target="_self" >
	<img src="https://get.microsoft.com/images/en-us%20dark.svg" width="200"/>
</a>
<a href="https://play.google.com/store/apps/details?id=code.a.software.OpenChess"><img src='https://shiftme.ca-soft.net/images/google-play-badge-resized-en.png' alt='German badge' height="54"/></a>


<svg xmlns="http://www.w3.org/2000/svg" fill="transparent"></svg>

![Chess.NET Screenshot](Assets/screenshot.png)

### Features
- Play against bots (e.g Stockfish oder Stupiod) or even online (if there are any other players)
- Drag & Drop pieces
- Time Control
- You can play puzzles (currently there are only three)
- Settings for your name, elo (Player 1 and Player 2) or bot settings (difficutly)
- GUI is localized in DE/EN
- Full chess rule implementations:
  - EN PASSANT!
  - Choose promotion!
  - Check, checkmate, stalemate, fifty-move rule and threefold repition implemented
  - **Castling (king-side & queen-side)** fully implemented
  - Illegal moves are reliably prevented

### Requirements
- `stockfish.exe` if you want to play against the engine!
  
### Contributors
- [Lisydra](https://linktr.ee/lisydra) (Illustrator of the comic figures)

### Credits

- [Sahne](https://github.com/BarioIsCoding/Sahne-Chess-Checkers-Pieces) chess pieces by BarioIsCoding (MIT-0), inspired by sadsnake1's Staunty and Tatiana
- [Stockfish](https://github.com/official-stockfish/Stockfish) chess engine (GPL-3.0). Stockfish is not part of Chess.NET; it can optionally be downloaded via a button in the app.

### License

The source code is licensed under the [MIT License](LICENSE).

The audio files in `Chess.NET/resources/sounds` are not covered by the MIT License. They are subject to the Pixabay Content License, see [THIRD-PARTY-NOTICES.md](Chess.NET/resources/sounds/THIRD-PARTY-NOTICES.md).