// This is not the final code it is just early testing see "RevisedProgram" for final code
namespace Hangman
{
    class Program
    {


    //--------------------------------------------------------------------------------------------------------------------------

        List<char> guessedLetters = new List<char>(); // A list to store the guessed letters
        static string secretWord = ""; // The word to guess
        static bool hasWon = false; // A flag to track if the user has won the game



        static void Main() // The main entry point of the program
        {
            Console.WriteLine("Welcome to Hangman!");

            Console.WriteLine("Please enter the secret word: ");
            secretWord = Console.ReadLine();

            Console.WriteLine($"The secret word has {secretWord.Length} letters.");

            DisplayWord(secretWord, ""); //calls the display word function to show the underscores for the secret word

            GuessLetter(""); //calls the guess letter function to allow the user to guess a letter

            ValidateInput(""); //calls the validate input function to validate the user input

            wincondition(""); //calls the win condition function to check if the user has won the game

            replay(); //calls the replay function to allow the user to play again
        }

        static void DisplayWord(string word, string guessedLetters) // this displayes the word with underscores for unguessed letters
        {
            Console.WriteLine("Reached DisplayWord function.");

            foreach (char letter in word)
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
        }

        static void GuessLetter(string guessedLetters) // this function allows the user to guess a letter
        {
            Console.WriteLine("Reached GuessLetter function.");

            Console.Write("Guess a letter: ");
            

            char guess = Console.ReadLine()[0];

            if (secretWord.Contains(guess))
            {
                guessedLetters += guess;

                Console.WriteLine("Correct guess!");

            }
            else
            {
                Console.WriteLine("Incorrect guess.");

                Console.WriteLine($"The letter '{guess}' is not in the word.");

                GuessLetter(guessedLetters); // calls the GuessLetter function recursively to allow the user to guess again
            }

            DisplayWord(secretWord, guessedLetters);
        }

        static void ValidateInput(string input) // this function validates the user input
        {
            Console.WriteLine("Reached ValidateInput function.");

            if (string.IsNullOrEmpty(input) || input.Length != 1 || !char.IsLetter(input[0])) // checks if the input is null, empty, not a single character, or not a letter using .IsnullOrEmpty, .Length, and .IsLetter methods
            {
                Console.WriteLine("Invalid input. Please enter a another or single letter.");

                return; // returns to the previous function if the input is invalid using the return statement
            }
        }

        static void wincondition(string guessedLetters) // this function checks if the user has won the game
        {
            Console.WriteLine("Reached WinCondition function.");

            foreach (char letter in secretWord)
            {
               if (!guessedLetters.Contains(letter))
                {
                    hasWon = false;
                    return; // returns to the previous function if the user has not won the game using the return statement
                }
                else
                {
                    hasWon = true;
                }
            }

            Console.WriteLine("Congratulations! You've guessed the word!");
        }
        
        static void replay() // this function allows the user to play again
        {
            Console.WriteLine("Reached Replay function.");

            Console.Write("Do you want to play again? (y/n): ");

            string input = Console.ReadLine();
            if (hasWon == true) // checks if the user has won the game using the wincondition function
            {
                Console.WriteLine("You have not won the game yet. Please finish the game before replaying.");
                return; // returns to the previous function if the user has not won the game using the return statement
            }
            if (input.ToLower() == "y")
            {
                Main(); // calls the main function to restart the game
            }
            else
            {
                Console.WriteLine("Thanks for playing!");
            }  
        return; // returns to the previous function if the user does not want to play again using the return statement
        }

       
    }
} 
