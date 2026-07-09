using System.Text.Json.Serialization;

namespace CurrencyConverter.Models
{
    /// <summary>
    /// Represents the data structure for a currency rate received from the NBU API.
    /// </summary>
    public class CurrencyRate
    {
        // [JsonPropertyName] tells the C# compiler which JSON key maps to this property.

        [JsonPropertyName("txt")]
        public string CurrencyName { get; set; } = string.Empty; // e.g., "Долар США"

        [JsonPropertyName("rate")]
        public double Rate { get; set; } // e.g., 41.25

        [JsonPropertyName("cc")]
        public string CurrencyCode { get; set; } = string.Empty; // e.g., "USD"
    }
}