namespace DivisorLib.Helpers;

public static class DivisorHelper
{
    public static int CountPositiveDivisors(int number)
    {
        if (number <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(number), "Number must be a positive integer.");
        }

        int count = 0;
        int limit = (int)Math.Sqrt(number);

        for (int i = 1; i <= limit; i++)
        {
            if (number % i == 0)
            {
                count++;
                
                if (i != number / i)
                {
                    count++;
                }
            }
        }

        return count;
    }
}
