/*
Tic-Tac-Toe Console Prototype

Commit history:
- feat: create console Tic-Tac-Toe board and main game loop
- feat: add player switching, move validation, win, and draw detection
- fix(feedback): improve invalid-input messages and replay behavior
- refactor: separate board, player, and game responsibilities
- docs(feedback): add pseudocode and implementation analysis

AI acknowledgement: This prototype and supporting documentation were drafted with AI assistance and reviewed/refined by me before submission.
*/

using System;
using System.Collections.Generic;

namespace TicTacToePrototype
{
    // Represents one player. Encapsulation is demonstrated through private state
    // and public, read-only properties. HumanPlayer extends this base class.
    public abstract class Player
    {
        private readonly char _mark;

        protected Player(char mark)
        {
            _mark = mark;
        }

        public char Mark => _mark;

        public abstract int ChooseMove(TicTacToeBoard board);
    }

    // A HumanPlayer supplies a move through console input. This override is a
    // basic polymorphism example: Player.ChooseMove can vary by player type.
    public sealed class HumanPlayer : Player
    {
        private readonly string _name;

        public HumanPlayer(string name, char mark) : base(mark)
        {
            _name = name;
        }

        public string Name => _name;

        public override int ChooseMove(TicTacToeBoard board)
        {
            while (true)
            {
                Console.Write($"{_name} ({Mark}), enter a position (1-9): ");
                string? input = Console.ReadLine();

                // Input is validated for formatting and for whether the selected
                // square is available, keeping the board rules in Board.
                if (!int.TryParse(input, out int position) || position < 1 || position > 9)
                {
                    Console.WriteLine("Invalid input: enter a whole number from 1 through 9.");
                    continue;
                }

                if (!board.IsSquareAvailable(position))
                {
                    Console.WriteLine("That square is already occupied. Choose another position.");
                    continue;
                }

                return position;
            }
        }
    }

    // Represents the Tic-Tac-Toe board and its rules. This custom class stores
    // the cells and owns move, win, and draw operations.
    public sealed class TicTacToeBoard
    {
        // Collection: a fixed 3x3 array stores every square and all board state.
        private readonly char[,] _cells = new char[3, 3]
        {
            { ' ', ' ', ' ' },
            { ' ', ' ', ' ' },
            { ' ', ' ', ' ' }
        };

        public void Render()
        {
            Console.Clear();
            Console.WriteLine("TIC-TAC-TOE");
            Console.WriteLine();

            for (int row = 0; row < 3; row++)
            {
                Console.WriteLine(" " + Display(row, 0) + " | " + Display(row, 1) + " | " + Display(row, 2));
                if (row < 2)
                    Console.WriteLine("---+---+---");
            }

            Console.WriteLine();
        }

        public bool IsSquareAvailable(int position)
        {
            if (!TryGetCoordinates(position, out int row, out int column))
                return false;

            return _cells[row, column] == ' ';
        }

        public void PlaceMark(int position, char mark)
        {
            if (!TryGetCoordinates(position, out int row, out int column))
                throw new ArgumentOutOfRangeException(nameof(position));

            if (_cells[row, column] != ' ')
                throw new InvalidOperationException("Cannot place a mark in an occupied square.");

            _cells[row, column] = mark;
        }

        public bool IsWinningMove(char mark)
        {
            // Check all rows and columns.
            for (int i = 0; i < 3; i++)
            {
                if (_cells[i, 0] == mark && _cells[i, 1] == mark && _cells[i, 2] == mark)
                    return true;

                if (_cells[0, i] == mark && _cells[1, i] == mark && _cells[2, i] == mark)
                    return true;
            }

            // Check both diagonals.
            return (_cells[0, 0] == mark && _cells[1, 1] == mark && _cells[2, 2] == mark)
                || (_cells[0, 2] == mark && _cells[1, 1] == mark && _cells[2, 0] == mark);
        }

        public bool IsFull()
        {
            for (int row = 0; row < 3; row++)
                for (int column = 0; column < 3; column++)
                    if (_cells[row, column] == ' ')
                        return false;

            return true;
        }

        private char Display(int row, int column)
        {
            return _cells[row, column] == ' ' ? (char)('1' + row * 3 + column) : _cells[row, column];
        }

        private static bool TryGetCoordinates(int position, out int row, out int column)
        {
            if (position < 1 || position > 9)
            {
                row = -1;
                column = -1;
                return false;
            }

            row = (position - 1) / 3;
            column = (position - 1) % 3;
            return true;
        }
    }

    // Coordinates the primary game loop and switches state between players.
    public sealed class TicTacToeGame
    {
        // Initialization: the board, player list, and starting player are created
        // before the loop so that all game state has a known starting value.
        private readonly TicTacToeBoard _board = new TicTacToeBoard();
        private readonly List<Player> _players = new List<Player>();
        private int _currentPlayerIndex;
        private bool _gameOver;

        public TicTacToeGame()
        {
            _players.Add(new HumanPlayer("Player 1", 'X'));
            _players.Add(new HumanPlayer("Player 2", 'O'));
            _currentPlayerIndex = 0;
        }

        public void Run()
        {
            // This loop updates state once per turn, renders meaningful board
            // information, and stops only after a win or draw.
            while (!_gameOver)
            {
                PlayTurn();

                if (CheckForTermination())
                    break;

                SwitchPlayer();
            }

            Console.WriteLine("Press Enter to continue.");
            Console.ReadLine();
        }

        private void PlayTurn()
        {
            _board.Render();
            Player current = _players[_currentPlayerIndex];

            int position = current.ChooseMove(_board);
            _board.PlaceMark(position, current.Mark);
            _board.Render();

            // State update: choosing a position changes board state immediately;
            // termination state is checked after each move.
        }

        private bool CheckForTermination()
        {
            Player current = _players[_currentPlayerIndex];

            if (_board.IsWinningMove(current.Mark))
            {
                Console.WriteLine($"Congratulations! {GetPlayerName(current)} ({current.Mark}) wins!");
                _gameOver = true;
                return true;
            }

            if (_board.IsFull())
            {
                Console.WriteLine("The game is a draw.");
                _gameOver = true;
                return true;
            }

            return false;
        }

        private void SwitchPlayer()
        {
            _currentPlayerIndex = (_currentPlayerIndex + 1) % _players.Count;
        }

        private static string GetPlayerName(Player player)
        {
            return player is HumanPlayer human ? human.Name : "Player";
        }
    }

    public static class Program
    {
        public static void Main()
        {
            Console.WriteLine("Two-player console Tic-Tac-Toe");

            // Replay behavior is kept separate from the game loop.
            bool playAgain = true;
            while (playAgain)
            {
                TicTacToeGame game = new TicTacToeGame();
                game.Run();

                playAgain = AskToPlayAgain();
            }

            Console.WriteLine("Thanks for playing!");
        }

        private static bool AskToPlayAgain()
        {
            while (true)
            {
                Console.Write("Play again? (y/n): ");
                string? answer = Console.ReadLine()?.Trim().ToLowerInvariant();

                if (answer == "y" || answer == "yes")
                    return true;

                if (answer == "n" || answer == "no")
                    return false;

                Console.WriteLine("Invalid response. Enter 'y' or 'n'.");
            }
        }
    }
}

/*
PART TWO — UPDATED PSEUDOCODE

Initialize board as empty 3x3 character array
Initialize player list with Player 1 ('X') and Player 2 ('O')
Initialize current player to Player 1
Initialize gameOver to false

WHILE gameOver is false:
    board.Render()
    currentPlayer = player at currentPlayerIndex
    REPEAT:
        Read move from currentPlayer
        Validate move is integer 1 through 9
        IF move is outside range OR square is occupied:
            Display user-friendly error
        ELSE:
            Exit validation loop
    Place mark on board
    board.Render()

    IF board contains three of currentPlayer.Mark in a row:
        Display win message
        Set gameOver to true
    ELSE IF board is full:
        Display draw message
        Set gameOver to true
    ELSE:
        Switch currentPlayerIndex to the next player

End loop
Ask whether to play again
If yes, create and run a new game
If no, exit

PART THREE — GAME LOOP ANALYSIS

Selected specification:
I selected Tic-Tac-Toe. The implementation follows the standard 3x3 rules:
players alternate X and O, a move must use an empty square 1–9, and the game ends
when a player completes a row/column/diagonal or the board becomes full.
The intentional addition was a replay prompt and stronger input validation.
This keeps the core mechanics unchanged while making the prototype more complete.

Linear and iterative processes:
Object setup in Main and the TicTacToeGame constructor is a linear setup phase.
The main while loop is iterative: it repeatedly renders, requests input, updates,
and checks termination. A move is an object-level state change; the loop observes
that state and decides whether to continue.

State management:
The board array stores occupied squares. The player list, current player index,
and gameOver flag track turn state and termination. PlaceMark changes the board,
SwitchPlayer changes the active player, and CheckForTermination changes gameOver.
The loop uses input through HumanPlayer.ChooseMove, updates through PlaceMark and
SwitchPlayer, and output through Render and status messages.

OOP and SOLID:
TicTacToeBoard is a custom class that encapsulates the 3x3 array and board rules.
Player and HumanPlayer demonstrate inheritance and polymorphism. The private board
and gameOver fields are hidden behind public methods, demonstrating encapsulation.
A base Player operation can be overridden by a HumanPlayer implementation.
Single Responsibility: Board manages cells/rules, Player manages player behavior,
and TicTacToeGame coordinates turns. Open/Closed: Player can be extended for a future
AI or remote player without changing Board. Interface Segregation and Dependency
Inversion are represented in principle by small, focused responsibilities, although
this small console app does not require separate interfaces or injected services.

Methods:
Run starts and controls the loop. PlayTurn renders and executes a move.
CheckForTermination applies win/draw rules. SwitchPlayer advances state.
AskToPlayAgain and validation methods isolate repeated input and error handling.
These methods keep loop code readable and each responsibility focused, supporting
SRP and easier testing or later change.

Variables:
_board, _players, _currentPlayerIndex, and _gameOver are initialized before Run,
because they are state needed across the whole game. A move position and input
string are local where they are used. The board array changes after every valid
move, the index changes after non-terminal turns, and gameOver changes at win/draw.
Local variables limit scope and reduce unintended state changes.

Revision and debugging:
Feedback was used to add replay handling, explicit 1–9 validation, occupied-square
validation, a readable board, and comments describing purpose. Responsibilities
were separated into board, player, and game classes to improve maintainability.
Debugging consisted of tracing turn transitions and board indices (1–9 to 0-based
coordinates), checking win/draw branches, and compiling/running complete games.
An occupied cell was prevented by validation before PlaceMark, and replay now creates
fresh state instead of retaining an old board.

Feedback not incorporated:
No computer opponent was added because it was not required and could complicate
turn semantics beyond the selected 3x3 design. A graphical interface was not added
because the specification is console-based.

Future improvements:
With more time I would add automated tests for wins/draws/invalid moves, an
optional AI through an additional Player subclass, and separate console rendering
from game state for easier testing. I would also move each class to a separate file
when the project is expanded beyond this single-file deliverable.
*/