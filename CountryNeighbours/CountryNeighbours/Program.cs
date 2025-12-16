using CountryNeighborus.Services;

namespace CountryNeighborus
{
    public class Program
    {
        private static readonly CountryService _countryService = new CountryService();

        static async Task Main(string[] args)
        {
            Console.WriteLine("Welcome to the Country neighbourhood Lookup");

            while (true)
            {
                Console.WriteLine("\n-------------------------------------------");
                Console.Write("Enter a Country Code or type 0 to quit: ");

                string? input = Console.ReadLine()?.Trim().ToUpperInvariant();

                if (string.IsNullOrEmpty(input))
                {
                    continue;
                }

                if (input.Equals("0", StringComparison.OrdinalIgnoreCase))
                {
                    break;
                }

                await DisplayNeighboursAsync(input);
            }

            Console.WriteLine("\n Thank you, Hope to See You Again!");
        }

        private static async Task DisplayNeighboursAsync(string countryCode)
        {
            Console.WriteLine("Loading ...");

            var (countryName, neighbors) = await _countryService.GetAdjacentCountryNamesAsync(countryCode);

            if (string.IsNullOrEmpty(countryName))
            {
                Console.WriteLine($"\nERROR: Country code '{countryCode.ToUpper()}' not found or API request failed.");
                Console.ResetColor();
                return;
            }

            Console.WriteLine($"\nNeighborus for {countryName} ({countryCode.ToUpperInvariant()}):");
            Console.ResetColor();

            if (neighbors.Count == 0)
            {
                Console.WriteLine($"- {countryName} has no land borders");
            }
            else
            {
                foreach (var name in neighbors)
                {
                    Console.WriteLine($"- {name}");
                }
            }
        }
    }
}