using System;

   public class Program
    {    
        static void Main() // Main is first method that will run at runtime
        {
            string secretword = "Dragon"; //stores secret word

            // declares a Char array, named guessedword that makes a new string of _ that is the length of the secret word. 
            //.ToCharArray is a built in unicode array in .net C# ecosystem Unicode defines over 172,000 characters, including arrows, mathematical signs, emojis, and decorative symbols, each with a unique code point you can copy, search, and use in code
            char[] guessedword = new string('_', secretword.Length).ToCharArray(); 

            //stores the amount of lives the Player is allowed
            int lives = 6;

            // a boolean that will change to True if the word is complete 
            bool wordcompleted = false;

            // a While loop that will run aslong as the Lives int is greater than 0 and the wordcompleted bool is false.
            while (lives > 0 && !wordcompleted)
            {
                //this line is printing on a new line using the escape sequence \n and concantinating a string then joining it the guessed word
                Console.WriteLine("\nWord: " + string.Join(" ", guessedword));

                //this line is printing the number of lives we have for runtime feedback
                Console.WriteLine("Lives" + lives);
                Console.WriteLine("guess a letter: ");

                // this line is declaring a instance of a char called guess. Char.ToUpper is taking the input of the user and making it uppercase
                // it does this by using parameters (Console.Readkey().KeyChar) 
                // by reading user input using .ReadKey then it uses .KeyChar to get the unicode of whatever the input is.
                char guess = char.ToUpper(Console.ReadKey().KeyChar);

                // this will print the above lines of code
                Console.WriteLine();

                // checks if the guess is a match for any char in the secretword
                bool correctguess = false;

                // a for loop that will first create the loop variable using this " int i = 0; "
                //next it will check for a condition & weather or not the loop should continue based on the condition in this case its " i < secretword.Length; "
                //finally it will increase the value of i after each iteration using " i++ "
                for (int i = 0; i < secretword.Length; i++)
                {
                    // here the loop is using an if statement to check if the secretword is equal to the guess
                    // if it is then the guessedword will be equal to the guess & correctguess will be true and the game will end.
                    if(secretword[i] == guess)
                    {
                        guessedword[i] = guess;
                        correctguess = true;
                    }

                    // in the case that the above if statement is not true the program moves to this one.
                    // this says that if the guess is not equal to the secret word then it will subtract player lives by using Lives --;
                    if (!correctguess)
                    {
                        lives --;
                        Console.WriteLine("Wrong Guess"); 
                    }

                    else
                    {
                        Console.WriteLine("Correct!");
                    }

                    wordcompleted = !new string(guessedword).Contains("_");

                }

                if (wordcompleted)
                {
                    Console.WriteLine("\nYou won!");

                    Console.WriteLine("The word was: " + secretword);
                }

                 else
                {
                    Console.WriteLine("\nGame Over!");
                    Console.WriteLine("The word was: " + secretword);
                }
            }  
        }
    }