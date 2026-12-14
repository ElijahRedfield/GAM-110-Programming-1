
public class Dice
{
    public int rolledValue {get; set;}

    public void RollDice(int diceValue)
    {
        Random randomroll = new Random();

        rolledValue = randomroll.Next(1, diceValue + 1);
            {
                Console.WriteLine("The rolled value is {0}", rolledValue);
            }
    }
         public void SetSides(int sides)
    {
        if (sides % 2 == 0)
        {
            // FEEDBACK: This is a good start. But you need to implement this in the RollDice method.
            // You can use the sides variable to determine the max value of the random number generator.
        }
        else
        {
            Console.WriteLine("Invalid Input. Please enter a number divisible by 2");
        }
    }
    }