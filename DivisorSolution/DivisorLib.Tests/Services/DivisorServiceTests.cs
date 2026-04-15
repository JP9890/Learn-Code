using DivisorLib.Services;

namespace DivisorLib.Tests.Services;

public class DivisorServiceTests
{
    private readonly IDivisorService _divisorService;

    public DivisorServiceTests()
    {
        _divisorService = new DivisorService();
    }

    [Fact]
    public void CountMatchingAdjacentDivisors_KIs15_Returns2()
    {
        int k = 15;
        int expectedResult = 2;

        int result = _divisorService.CountMatchingAdjacentDivisors(k);

        Assert.Equal(expectedResult, result);
    }
    
    [Theory]
    [InlineData(3, 1)]
    [InlineData(5, 1)]
    public void CountMatchingAdjacentDivisors_ValidSmallInputs_ReturnsExpectedCount(int k, int expectedResult)
    {
        int result = _divisorService.CountMatchingAdjacentDivisors(k);

        Assert.Equal(expectedResult, result);
    }

    [Theory]
    [InlineData(1)]
    [InlineData(0)]
    [InlineData(-5)]
    public void CountMatchingAdjacentDivisors_InvalidInputs_ThrowsArgumentOutOfRangeException(int k)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => _divisorService.CountMatchingAdjacentDivisors(k));
    }
}
