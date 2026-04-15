using DivisorLib.Helpers;

namespace DivisorLib.Tests.Helpers;

public class DivisorHelperTests
{
    [Theory]
    [InlineData(2, 2)]
    [InlineData(4, 3)]
    [InlineData(6, 4)]
    [InlineData(15, 4)]
    [InlineData(16, 5)]
    public void CountPositiveDivisors_ValidNumbers_ReturnsCorrectDivisorCount(int number, int expectedCount)
    {
        int result = DivisorHelper.CountPositiveDivisors(number);

        Assert.Equal(expectedCount, result);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    [InlineData(-10)]
    public void CountPositiveDivisors_InvalidNumbers_ThrowsArgumentOutOfRangeException(int number)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => DivisorHelper.CountPositiveDivisors(number));
    }
}
