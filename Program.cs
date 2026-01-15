using RealMission2;

// Jooyoung Jeon, Section 4
// Main Program Branch

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Welcome to the dice throwing simulator!");
        Console.WriteLine();
        Console.Write("How many dice rolls would you like to simulate? ");
        
        int numOfRolls = int.Parse(Console.ReadLine());

        int[] results = RollDice.RollingDice(numOfRolls);
        
        Console.WriteLine();
        Console.WriteLine("DICE ROLLING SIMULATION RESULTS");
        Console.WriteLine("Each \"*\" represents 1% of the total number of rolls.");
        Console.WriteLine("Total number of rolls = " + numOfRolls + ".");
        Console.WriteLine();

        int[] counts = new int[13];

        foreach (int i in results)
        {
            counts[i]++;
        }

        int total = numOfRolls;

        for (int i = 2; i <= 12; i++)
        {
            int percentage = counts[i] * 100 / total;
            
            Console.Write($"{i}: ");

            for (int j = 0; j < percentage; j++)
            {
                Console.Write("*");
            }
            
            Console.WriteLine();
        }
        
        Console.WriteLine();
        Console.WriteLine("Thank you for using the dice throwing simulator. " + "See you next time!");
    }
}