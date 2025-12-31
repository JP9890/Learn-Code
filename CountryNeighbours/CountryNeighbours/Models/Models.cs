using System.Text.Json.Serialization;

namespace CountryNeighborus.Models
{
    public class CountryName
    {
        [JsonPropertyName("common")]
        public string Common { get; set; } = string.Empty;
    }

    public class Country
    {
        [JsonPropertyName("name")]
        public CountryName Name { get; set; } = new CountryName();

        [JsonPropertyName("cca2")]
        public string Code2Letter { get; set; } = string.Empty;

        [JsonPropertyName("borders")]
        public List<string>? BorderCodes { get; set; }

        public string FullName => Name.Common;
    }
}