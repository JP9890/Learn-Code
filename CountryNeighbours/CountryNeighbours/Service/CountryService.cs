using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text.Json;
using System.Threading.Tasks;
using CountryNeighborus.Models;

namespace CountryNeighborus.Services
{
    public class CountryService
    {
        private static readonly HttpClient _httpClient = new();
        private const string BaseApiUrl = "https://restcountries.com/v3.1";

        public async Task<(string CountryName, List<string> NeighborNames)> GetAdjacentCountryNamesAsync(string countryCode)
        {
            string code = countryCode.Trim().ToUpperInvariant();

            var country = await FetchCountryByCodeAsync(code);

            if (country == null)
            {
                return (string.Empty, new List<string>());
            }

            if (country.BorderCodes == null || country.BorderCodes.Count == 0)
            {
                return (country.FullName, new List<string>());
            }

            string borderCodesList = string.Join(",", country.BorderCodes);
            var neighborCountries = await FetchCountriesByCodeListAsync(borderCodesList);

            var neighborNames = neighborCountries
                .Select(c => c.FullName)
                .OrderBy(name => name)
                .ToList();

            return (country.FullName, neighborNames);
        }

        private async Task<Country?> FetchCountryByCodeAsync(string Countrycode)
        {
            string url = $"{BaseApiUrl}/alpha/{Countrycode}?fields=name,cca2,borders";
            try
            {
                var response = await _httpClient.GetStringAsync(url);
                if (response.Trim().StartsWith("["))
                {
                    var countries = JsonSerializer.Deserialize<List<Country>>(response);
                    return countries?.FirstOrDefault();
                }
                else
                {
                    var country = JsonSerializer.Deserialize<Country>(response);
                    return country;
                }
            }
            catch (HttpRequestException ex)
            {
                Console.WriteLine($"\n[API Network Error] {ex.Message}");
                return null;
            }
        }

        private async Task<List<Country>> FetchCountriesByCodeListAsync(string borderCodes)
        {
            string url = $"{BaseApiUrl}/alpha?codes={borderCodes}&fields=name,cca2";
            try
            {
                var response = await _httpClient.GetStringAsync(url);
                var countries = JsonSerializer.Deserialize<List<Country>>(response);
                return countries ?? new List<Country>();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"\n[API Error] fetching neighbors: {ex.Message}");
                return new List<Country>();
            }
        }
    }
}