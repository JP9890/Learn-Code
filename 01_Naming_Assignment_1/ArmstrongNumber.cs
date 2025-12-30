using System;

namespace ArmstrongNumber
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.Write("\nPlease Enter the Number to Check for Armstrong: ");
            string input = Console.ReadLine();

            if (int.TryParse(input, out int inputNumber))
            {
                int sumOfPowers = CalculateArmstrongSum(inputNumber);

                if (inputNumber == sumOfPowers)
                {
                    Console.WriteLine($"\n {inputNumber} is an Armstrong Number.");
                }
                else
                {
                    Console.WriteLine($"\n {inputNumber} is NOT an Armstrong Number.");
                }
            }
            else
            {
                Console.WriteLine("\n Invalid input. Please enter a numeric integer.");
            }
        }

        static int CalculateArmstrongSum(int number)
        {
            int numberOfDigits = CalculateNumberOfDigits(number);
            int armstrongSum = 0;
            int tempNumber = number;

            while (tempNumber > 0)
            {
                int digit = tempNumber % 10;
                armstrongSum += (int)Math.Pow(digit, numberOfDigits);
                tempNumber /= 10;
            }

            return armstrongSum;
        }

        static int CalculateNumberOfDigits(int number)
        {
            if (number == 0) return 1;

            int count = 0;
            int tempNumber = number;

            while (tempNumber > 0)
            {
                tempNumber /= 10;
                count++;
            }

            return count;
        }
    }
}