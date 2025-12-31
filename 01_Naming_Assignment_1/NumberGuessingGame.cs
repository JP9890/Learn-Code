using System;

namespace NumberGuessingGame
{
    class Program
    {
        private const int MinNumber = 1;
        private const int MaxNumber = 100;
        private static readonly Random _random = new Random();

        static void Main(string[] args)
        {
            PlayGuessingGame();
        }

        static void PlayGuessingGame()
        {
            int secretNumber = _random.Next(MinNumber, MaxNumber + 1);
            int numberOfGuesses = 0;
            bool isGuessedRight = false;

            Console.Write($"Guess a number between {MinNumber} & {MaxNumber}: ");

            while (!isGuessedRight)
            {
                string input = Console.ReadLine();

                if (!IsValidGuess(input, out int guess))
                {
                    Console.Write($"Please enter a vaid number between {MinNumber} and {MaxNumber}: ");
                    continue;
                }

                numberOfGuesses++;

                if (guess < secretNumber)
                {
                    Console.Write("Too low. Guess again: ");
                }
                else if (guess > secretNumber)
                {
                    Console.Write("Too high. Guess again: ");
                }
                else
                {
                    Console.WriteLine($"You guessed the secret number ({secretNumber}) in {numberOfGuesses} guesses!");
                    isGuessedRight = true;
                }
            }
        }

        static bool IsValidGuess(string input, out int result)
        {
            if (!int.TryParse(input, out result)) 
                    return false;

            return result >= MinNumber && result <= MaxNumber;
        }
    }
}