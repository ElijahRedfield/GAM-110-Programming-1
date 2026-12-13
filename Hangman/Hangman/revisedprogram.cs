
// This is final code project 

using System;

class Program
{
    static void Main()
    {
        Console.Write("Player 1 Name: ");
        string player1 = Console.ReadLine();

        Console.Write("Player 2 Name: ");
        string player2 = Console.ReadLine();

        int player1Wins = 0;
        int player1Losses = 0;
        int player2Wins = 0;
        int player2Losses = 0;

        string chooser = player1;
        string guesser = player2;

        bool playAgain = true;

        while (playAgain)
        {
            string secretWord;

            // Get valid secret word
            do
            {
                Console.Clear();

                Console.Write($"{chooser}, enter a secret word: ");

                secretWord = Console.ReadLine()
                    .Trim()
                    .ToUpper();

                if (string.IsNullOrWhiteSpace(secretWord)
                    || !secretWord.All(char.IsLetter))
                {
                    Console.WriteLine("Word must contain letters only.");
                    Console.WriteLine("Press any key...");
                    Console.ReadKey();
                }

            } while (
                string.IsNullOrWhiteSpace(secretWord)
                || !secretWord.All(char.IsLetter));

            Console.Clear();

            Console.WriteLine("Pass the computer to the guesser...");
            Console.WriteLine("Press any key to continue.");
            Console.ReadKey();

            Console.Clear();

            HashSet<char> guessedLetters = new HashSet<char>();

            int failures = 0;
            bool roundOver = false;

            while (!roundOver)
            {
                Console.Clear();

                // Hangman Art
                DisplayHangman(failures);

                // Display word pattern
                Console.Write("\nWord: ");

                foreach (char letter in secretWord)
                {
                    if (guessedLetters.Contains(letter))
                    {
                        Console.Write(letter + " ");
                    }
                    else
                    {
                        Console.Write("_ ");
                    }
                }

                Console.WriteLine();

                Console.WriteLine($"\nWord Length: {secretWord.Length}");

                Console.Write("Guessed Letters: ");

                foreach (char letter in guessedLetters.OrderBy(c => c))
                {
                    Console.Write(letter + " ");
                }

                Console.WriteLine();

                Console.WriteLine($"Failures: {failures}/4");

                Console.Write($"\n{guesser}, guess a letter: ");

                string input = Console.ReadLine()
                    .Trim()
                    .ToUpper();

                // Validation
                if (input.Length != 1 ||
                    !char.IsLetter(input[0]))
                {
                    Console.WriteLine("Invalid input. Enter one letter.");
                    Console.ReadKey();
                    continue;
                }

                char guess = input[0];

                if (guessedLetters.Contains(guess))
                {
                    Console.WriteLine("You already guessed that letter.");
                    Console.ReadKey();
                    continue;
                }

                guessedLetters.Add(guess);

                // Correct Guess
                if (secretWord.Contains(guess))
                {
                    Console.WriteLine("Correct!");

                    bool allLettersFound =
                        secretWord.Distinct()
                                  .All(letter =>
                                        guessedLetters.Contains(letter));

                    if (allLettersFound)
                    {
                        Console.Clear();

                        DisplayHangman(failures);

                        Console.WriteLine($"\n{guesser} wins!");
                        Console.WriteLine($"The word was: {secretWord}");

                        if (guesser == player1)
                        {
                            player1Wins++;
                            player2Losses++;
                        }
                        else
                        {
                            player2Wins++;
                            player1Losses++;
                        }

                        roundOver = true;
                    }
                }
                else
                {
                    failures++;

                    Console.WriteLine("Incorrect!");

                    if (failures == 4)
                    {
                        Console.Clear();

                        DisplayHangman(failures);

                        Console.WriteLine($"\n{chooser} wins!");
                        Console.WriteLine($"The word was: {secretWord}");

                        if (chooser == player1)
                        {
                            player1Wins++;
                            player2Losses++;
                        }
                        else
                        {
                            player2Wins++;
                            player1Losses++;
                        }

                        roundOver = true;
                    }
                }

                if (!roundOver)
                {
                    Console.WriteLine("Press any key...");
                    Console.ReadKey();
                }
            }

            Console.WriteLine("\n=== SCOREBOARD ===");

            Console.WriteLine(
                $"{player1} - Wins: {player1Wins} Losses: {player1Losses}");

            Console.WriteLine(
                $"{player2} - Wins: {player2Wins} Losses: {player2Losses}");

            Console.Write("\nPlay another round? (Y/N): ");

            string replay =
                Console.ReadLine()
                .Trim()
                .ToUpper();

            if (replay == "Y" || replay == "YES")
            {
                // Swap players
                string temp = chooser;
                chooser = guesser;
                guesser = temp;
            }
            else
            {
                playAgain = false;
            }
        }

        Console.WriteLine("\n=== FINAL SCORE ===");

        Console.WriteLine(
            $"{player1} - Wins: {player1Wins} Losses: {player1Losses}");

        Console.WriteLine(
            $"{player2} - Wins: {player2Wins} Losses: {player2Losses}");

        Console.WriteLine("\nThanks for playing!");
    }

    static void DisplayHangman(int failures)
    {
        switch (failures)
        {
            case 0:
                Console.WriteLine(" +---+");
                Console.WriteLine(" |   |");
                Console.WriteLine("     |");
                Console.WriteLine("     |");
                Console.WriteLine("     |");
                Console.WriteLine("     |");
                Console.WriteLine("=======");
                break;

            case 1:
                Console.WriteLine(" +---+");
                Console.WriteLine(" |   |");
                Console.WriteLine(" O   |");
                Console.WriteLine("     |");
                Console.WriteLine("     |");
                Console.WriteLine("     |");
                Console.WriteLine("=======");
                break;

            case 2:
                Console.WriteLine(" +---+");
                Console.WriteLine(" |   |");
                Console.WriteLine(" O   |");
                Console.WriteLine(" |   |");
                Console.WriteLine(" |   |");
                Console.WriteLine("     |");
                Console.WriteLine("=======");
                break;

            case 3:
                Console.WriteLine(" +---+");
                Console.WriteLine(" |   |");
                Console.WriteLine(" O   |");
                Console.WriteLine("/|\\  |");
                Console.WriteLine(" |   |");
                Console.WriteLine("     |");
                Console.WriteLine("=======");
                break;

            case 4:
                Console.WriteLine(" +---+");
                Console.WriteLine(" |   |");
                Console.WriteLine(" O   |");
                Console.WriteLine("/|\\  |");
                Console.WriteLine(" |   |");
                Console.WriteLine("/ \\  |");
                Console.WriteLine("=======");
                break;
        }
    }
}
