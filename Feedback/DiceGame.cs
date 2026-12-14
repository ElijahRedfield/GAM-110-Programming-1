using System;
// Feedback comments will be labeled as FEEDBACK:
// DiceGame is the main functionality of the game
class DiceGame
{
    // FEEDBACK: The game shouldn't be all run within main. Split up each round into its own method
    static void roundOne()
    {
        // Round one: Will the dice be even or uneven?
        Console.WriteLine("\nRound one: Will the dice be even or uneven?\nType 1 for uneven, 2 for even.");
    }

    static void roundTwo()
    {
        // Round two: Will the next roll be higher or lower than the last?
        Console.WriteLine("\nRound two: Will the next roll be higher or lower than the last?\nType 1 for less than, 2 for higher. If the value is the same both answers work");
    }

    static void roundThree()
    {
        // Round three: Can you guess what the next dice value will be?
        Console.WriteLine("\nRound three: Can you guess what the next dice value will be?");
    }
    // FEEDBACK: Create a new Player class that tracks the player's number of games played and the number of correct guessed from each game.
    class Player
    {
        public int gamesPlayed { get; set; }
        public int correctGuesses { get; set; }

        public void DisplayPlayerInfo()
        {
            Console.WriteLine("Games Played: {0}", gamesPlayed);
            Console.WriteLine("Correct Guesses: {0}", correctGuesses);
        }
    }

    // FEEDBACK: Display the player class information. after each round of the game.
    static void Main(string[] args)
    {
        Dice gameDice = new Dice();
        string input = string.Empty;
        int numCorrect = 0;

        // FEEDBACK: Condense this into its own intro and rules method.
        Console.WriteLine("Welcome to the game of chance!\n");

       
        
        gameDice.SetSides(SetSides());

        Console.WriteLine("In this game you will will try to guess the value of dice rolls. in three rounds");
        Console.WriteLine(
            "1. The number will be even or uneven.\n" +
            "2. The number will be higher or lower than the previous number.\n" +
            "3. The exact value of the dice the next dice roll");

        // FEEDBACK: This game could benefit from being able to choose a difficulty. Create a method for choosing number of sides of a dice to be used.
    static int SetSides()
        {
            Console.WriteLine("\nChoose your difficulty. Type 1 for easy (6 sided dice), 2 for medium (8 sided dice), or 3 for hard (12 sided dice).");
            string difficultyInput = Console.ReadLine();
            int sides = 6; // default to easy

            if (difficultyInput == "2")
            {
                sides = 8;
            }
            else if (difficultyInput == "3")
            {
                sides = 12;
            }

            return sides;
        }


        roundOne();

        // FEEDBACK: Getting input should be moved to its own method to remove repeated code.
    void UserInput()
        {
            do
            {
                input = Console.ReadLine();

                if (input != "1" && input != "2")
                {
                    Console.WriteLine("Invalid Input");
                }
            }
            while (input != "1" && input != "2");
        }   
        // FEEDBACK: Allow for more dice roll options. ie 4 sided, 6 sided, 8 sided, etc. Just keep the options divisible by 2
        gameDice.RollDice(SetSides());

        // FEEDBACK: This does not display if you guessed incorrectly. Please correct this
        if ((gameDice.rolledValue % 2 == 0)  && input == "2")
        {
            Console.WriteLine("You guessed correctly! The Value was {0}", gameDice.rolledValue);
            numCorrect++;
        }
        else if ((gameDice.rolledValue % 2 != 0) && input == "1")
        {
            Console.WriteLine("You guessed incorrectly. The Value was {0}", gameDice.rolledValue);
        }
 
        // FEEDBACK: For better readability. When moving this to a method make this multiple lines.
       roundTwo();

        int lastRole = gameDice.rolledValue;
        
        UserInput();

        gameDice.RollDice(SetSides());

        // FEEDBACK: Can you apply a better method for checking these?
        bool guessedHigher = input == "2";
        bool guessedLower = input == "1";
        bool isSame = gameDice.rolledValue == lastRole;
        bool isHigher = gameDice.rolledValue > lastRole;
        bool isLower = gameDice.rolledValue < lastRole;

        bool isCorrect = isSame ||
                         (guessedHigher && isHigher) ||
                         (guessedLower && isLower);

        if (isCorrect)
        {
            Console.WriteLine("You guessed correctly! The value was {0}.", gameDice.rolledValue);
            numCorrect++;
        }
        else
        {
            Console.WriteLine("You didn't guess correctly. The value was {0}.", gameDice.rolledValue);
        }

        roundThree();

        do
        {
            input = Console.ReadLine();

            // FEEDBACK: Apply a better method for checking for valid int input
            // FEEDBACK: Change this to check valid input that matches the range based on a the custom sides chosen for the gameDice
            if (input != "1" && input != "2" && input != "3" && input != "4" && input != "5" && input != "6")
            {
                Console.WriteLine("Invalid input try again.");
            }
        } while (input != "1" && input != "2" && input != "3" && input != "4" && input != "5" && input != "6"); //FEEDBACK: Apply a better method for checking valid choices

        gameDice.RollDice(6);

        // FEEDBACK: This is not telling you if you got the guess wrong. It also does not display the value rolled. Please correct this
        if (gameDice.rolledValue == int.Parse(input))
        {
            Console.WriteLine("You got it right!");
            numCorrect++;
        }

        // FEEDBACK: The game ends abruptly here. Make the game ask if the player wants to replay.
        Console.WriteLine("\nIn total you got {0} correct!", numCorrect);
        Console.WriteLine("\nThanks for playing!" + " Would you like to play again? Type Y for yes or N for no.");

    void ReplayGame()
        {
            string replayInput = Console.ReadLine();
            if (replayInput.ToUpper() == "Y")
            {
                Main(args); // Restart the game
            }
            else if (replayInput.ToUpper() == "N")
            {
                Console.WriteLine("Thanks for playing!");
                Environment.Exit(0); // Exit the game
            }
            else
            {
                Console.WriteLine("Invalid input. Please type Y for yes or N for no.");
                ReplayGame(); // Ask again
            }
        }

        ReplayGame();
    }
}