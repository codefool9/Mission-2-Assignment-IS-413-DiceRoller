using System.Security.AccessControl;

namespace DiceRollerProject 
{
    class DiceRoller
    {
        public static void Main(string[] args)
        {
            // welcoming message and user input
            Console.WriteLine("Welcome to the dice throwing simulator");
            Console.WriteLine("How many dice rolls would you like to simulate?");
            int numOfRolls = int.Parse(Console.ReadLine() ?? "0");

            // creates a new instance of the dice simulator and gets the results
            DiceSimulator simulator = new DiceSimulator();
            int[] rollResults = simulator.DiceCalculator(numOfRolls);
            Console.WriteLine($"DICE ROLLING SIMULATION RESULTS");
            Console.WriteLine($"Each \"*\" represents 1% of the total number of rolls.");
            Console.WriteLine($"Total number of rolls = {numOfRolls} times:");

            // getting the percentage results
            for (int i = 2; i <= 12; i++)
            {
                double percentage = ((double)rollResults[i]);
                string stars = new string('*', (int)Math.Round((percentage / numOfRolls) * 100));
                Console.WriteLine($"{i}: {stars}");
            }
            Console.WriteLine("\nThank you for using the dice throwing simulator. Goodbye!");
        }
    }

    class DiceSimulator
    {
        public int[] DiceCalculator(int rolls)
        {
            // simulates rolling two six-sided dice
            int dice = 2;
            Random rand = new Random();
            int[] results = new int[dice * 6 + 1];
            for (int i = 0; i < rolls; i++)
            {
                int die1 = rand.Next(1, 7);
                int die2 = rand.Next(1, 7);
                results[die1 + die2]++;
            }
            return results;
        }
    }
}
