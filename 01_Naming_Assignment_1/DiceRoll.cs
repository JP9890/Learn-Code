using System;

namespace DiceRoll
{
    class Program
    {
        private static readonly Random _random = new Random();

        static void Main(string[] args)
        {
            const int DieSides = 6;
            bool continuePlaying = true;

            while (continuePlaying)
            {
                Console.Write("Ready to roll? Press Enter to roll or 'Q' to Quit: ");
                string userResponse = Console.ReadLine();

                if (string.Equals(userResponse, "Q", StringComparison.OrdinalIgnoreCase))
                {
                    Console.WriteLine("Thanks for playing!");
                    continuePlaying = false;
                }
                else
                {
                    int result = RollDice(DieSides);
                    Console.WriteLine($"You have rolled a {result}");
                }
            }
        }

        static int RollDice(int numberOfSides)
        {
            return _random.Next(1, numberOfSides + 1);
        }
    }
}