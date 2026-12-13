using System; // using directive to include the System namespace, which contains fundamental classes and base classes that define commonly-used value and reference data types, events and event handlers, interfaces, attributes, and processing exceptions
using Insult_Generator_List; // using directive to include the Insult_Generator_List namespace, which contains the InsultList class

namespace Insult_Generator // namespace declaration to organize code and avoid naming conflicts
{
    class Program
    {
        static void Main(string[] args) // entry point of program this runs first
        {
            Console.WriteLine("Welcome to the Insult Generator!");
            Console.WriteLine("Please enter a name to insult:");
            string name = Console.ReadLine(); // read user input and store it in the variable name

            string insult = GenerateInsult(name); // call the GenerateInsult method and store the result in the insult variable
            Console.WriteLine(insult);

            AddInsult(""); // call the AddInsult method to allow the user to add a new insult to the list

            Console.WriteLine("Here are the insults you added:");
            foreach (string userInsult in InsultList.UserAddedInsults) // loop through the UserAddedInsults array and print each insult to the console
            {
                Console.WriteLine(userInsult);
            }
            
            replay(); // call the replay method to ask the user if they want to insult another name
        }

        static string GenerateInsult(string name) // method to generate a random insult based on the provided name
        {
            Random rand = new Random(); // create a new instance of the Random class to generate random numbers
            int index = rand.Next(InsultList.insults.Length); // generate a random index based on the length of the insults array
            return InsultList.insults[index]; // return the insult at the randomly generated index
        }

        static void replay() // method to ask the user if they want to insult another name
        {
            Console.WriteLine("Would you like to insult another name? (y/n)");
            string response = Console.ReadLine().ToLower(); // read user input and convert it to lowercase for easier comparison

            if (response == "y") // if the user responds with 'y', call the Main method again to restart the insult generation process
            {
                Main(null);
            }
            else // if the user responds with anything other than 'y', exit the program with a thank you message
            {
                Console.WriteLine("Thank you for using the Insult Generator. you peice of shit!");
            }
        }

        static void AddInsult(string insult) // method to add a new insult to the UserAddedInsults array
        {
            Console.WriteLine("Please enter a new insult to add to the list:");
            insult = Console.ReadLine();

            Array.Resize(ref InsultList.UserAddedInsults, InsultList.UserAddedInsults.Length + 1); // resize the UserAddedInsults array to accommodate the new insult
            InsultList.UserAddedInsults[InsultList.UserAddedInsults.Length - 1] = insult; // add the new insult to the end of the UserAddedInsults array
        }
    }
}