using System;

//--------------------------------------------------------------------------------------------------class Program---------------------------------------------------------------------------------------------------------------------------------------------------------
class Program 
{
    // The Scoreboard's main execution this is where the program will start come runtime 
    static void Main(string[] args)
    {
        User[] PlayerArray = new User[4]; //User[] is declaring an Array "PlayerArray" is the name of the Array = new int[4] is making 4 new player slots.
                                        // to be clear new int[4] is not making player objects/variables its just creating space for them

        Random randomscore = new Random(); // new Random(); assignes a random number to randomscore "Random" being a keyword in C#

        // Fills the PlayerArray with new players
        for (int i = 0; i < PlayerArray.Length; i++)
        {
            PlayerArray[i] = new User(randomscore);
        }


        // Iterates through each player and display's their score total for all rounds
        foreach (User player in PlayerArray)
        {
            DisplayScore(player.CalculateScore());
        } 
    }

    // TODO DisplayScore Method

    static void DisplayScore(int roundScore)
    {
        Console.WriteLine($"PlayerScore {roundScore}");
    }

}//----------------------------------------------------------------------------------------------End class Program---------------------------------------------------------------------------------------------------------------------------------------------------------



//-------------------------------------------------------------------Player Class------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
 class User
{
    // Player class constructor. Assigns random roundscores on construction
    public User (Random roundScore) 
    {
        roundScores = [roundScore.Next(0, 10)];
    }
    // int array to hold the roundscores for the player
    public int[] roundScores {  get; set; } = new int[1];

    // This section will calculate each players scores based off of each core in roundscores.
    public int CalculateScore()
    {
        int total = 0; // sets a baseline int to start calculating scores

        foreach (int score in roundScores) // loops through roundScores and find each score then adds them to total which is 0 
        {
            total += score;
        }
        return total; // returns the total
    }
}//-------------------------------------------------------------------End Player Class------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
