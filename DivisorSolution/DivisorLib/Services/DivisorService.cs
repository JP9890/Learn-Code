using DivisorLib.Helpers;

namespace DivisorLib.Services;

public class DivisorService : IDivisorService
{
    public int CountMatchingAdjacentDivisors(int k)
    {
        if (k <= 1)
        {
            throw new ArgumentOutOfRangeException(nameof(k), "Input k must be greater than 1.");
        }

        int matchingCount = 0;

        int previousDivisorsCount = DivisorHelper.CountPositiveDivisors(2);

        for (int n = 2; n < k; n++)
        {
            int currentDivisorsCount = DivisorHelper.CountPositiveDivisors(n + 1);

            if (previousDivisorsCount == currentDivisorsCount)
            {
                matchingCount++;
            }

            previousDivisorsCount = currentDivisorsCount;
        }

        return matchingCount;
    }
}
