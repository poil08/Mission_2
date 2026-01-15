namespace RealMission2;

// Second class that has RollingDice method

public class RollDice
{
    public static int[] RollingDice(int numOfRolls)
    {
        Random rnd = new Random();
        
        int[] sums = new int[numOfRolls];

        for (int i = 0; i < numOfRolls; i++)
        {
            int dice1 = rnd.Next(1, 7);
            int dice2 = rnd.Next(1, 7);

            sums[i] = dice1 + dice2;
        }

        return sums;
    }
}