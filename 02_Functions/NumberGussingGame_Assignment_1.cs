using System;

namespace NumberGuessingGame
{
    class Program
    {
        private const int MinNumber = 1;
        private const int MaxNumber = 100;
        
        static void Main(string[] args)
        {
            Random random = new Random();
            int targetNumber = random.Next(MinNumber, MaxNumber + 1);
            int guessCount = 0;
            bool isGuessedRight = false;

            string currentMessage = $"Guess a number between {MinNumber} and {MaxNumber}: ";

            while (!isGuessedRight)
            {
                Console.Write(currentMessage);
                string input = Console.ReadLine();

                if (!IsValidInput(input, out int guessedNumber))
                {
                    currentMessage = $"Please enter a number between {MinNumber} to {MaxNumber}: ";
                    continue;
                }

                guessCount++;

                if (guessedNumber < targetNumber)
                {
                    currentMessage = "Too low. Please Guess again: ";
                }
                else if (guessedNumber > targetNumber)
                {
                    currentMessage = "Too High. Please Guess again: ";
                }
                else
                {
                    Console.WriteLine($"You guessed it in {guessCount} guesses!");
                    isGuessedRight = true;
                }
            }
        }

        static bool IsValidInput(string input, out int result)
        {
            if (!int.TryParse(input, out result)) 
                    return false;

            return result >= MinNumber && result <= MaxNumber;
        }
    }
}