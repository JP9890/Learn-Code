using System;
using System.Collections.Generic;
using System.Linq;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            var (arraySize, totalQueries) = InputReader.GetConfiguration();

            long[] numericData = InputReader.GetNumericData(arraySize);

            var meanCalculator = new RangeMeanCalculator(numericData);

            for (int i = 0; i < totalQueries; i++)
            {
                var (lowerBound, upperBound) = InputReader.ReadTwoInputs();
                
                long averageFloor = meanCalculator.CalculateFloorMean(lowerBound, upperBound);
                Console.WriteLine(averageFloor);
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}

public class RangeMeanCalculator
{
    private readonly long[] _prefixSums;

    public RangeMeanCalculator(long[] numbers)
    {
        _prefixSums = new long[numbers.Length + 1];
        
        for (int i = 0; i < numbers.Length; i++)
        {
            _prefixSums[i + 1] = _prefixSums[i] + numbers[i];
        }
    }

    public long CalculateFloorMean(int start, int end)
    {
        if (IsRangeInvalid(start, end))
            return 0;

        long rangeSum = _prefixSums[end] - _prefixSums[start - 1];
        int count = end - start + 1;

        return rangeSum / count;
    }

    private bool IsRangeInvalid(int start, int end)
    {
        return start < 1 || end >= _prefixSums.Length || start > end;
    }
}

public static class InputReader
{
    public static long[] GetNumericData(int size)
    {
        string[] inputArray = GetUserInput();
        
        if (inputArray.Length != size)
            throw new Exception($"Input Error: Expected {size} numbers.");

        return inputArray.Select((inputArray, index) => 
        {
            if (!long.TryParse(token, out long value))
                throw new FormatException($"Value '{inputArray}' at position {index + 1} is not a valid number.");
            
            return value;
        }).ToArray();
    }

    private static (int, int) ReadTwoInputs()
    {
        string[] twoNumbersString = GetUserInput();

        if (twoNumbersString.Length < 2)
            throw new FormatException("Input Error: Expected at least two numbers.");

        if (int.TryParse(twoNumbersString[0], out int first) && int.TryParse(twoNumbersString[1], out int second))
        {
            return (first, second);
        }

        throw new Exception($"Input Error: Could not parse input as integers.");
    }

    private static string[] GetUserInput()
    {
        string? userInput = Console.ReadLine();
        
        if (string.IsNullOrWhiteSpace(userInput))
            return Array.Empty<string>();

        return userInput.Split(' ', StringSplitOptions.RemoveEmptyEntries);
    }
}