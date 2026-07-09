using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Text.Json;
using System.Threading.Tasks;
using CurrencyConverter.Models;

namespace CurrencyConverter.Services
{
    /// <summary>
    /// Service responsible for fetching live exchange rates from the National Bank of Ukraine (NBU) API.
    /// </summary>
    public class CurrencyApiService
    {
        // HttpClient is used to send HTTP requests and receive HTTP responses.
        // It is recommended to reuse a single instance to avoid socket exhaustion.
        private readonly HttpClient _httpClient;

        // The endpoint URL that returns all currency rates relative to Ukrainian Hryvnia (UAH) in JSON format
        private const string ApiUrl = "https://bank.gov.ua/NBUStatService/v1/statistf/exchange?json";

        public CurrencyApiService()
        {
            _httpClient = new HttpClient();
        }

        /// <summary>
        /// Fetches all available currency rates asynchronously.
        /// </summary>
        /// <returns>A list of CurrencyRate objects, or null if the request fails.</returns>
        public async Task<List<CurrencyRate>?> GetExchangeRatesAsync()
        {
            try
            {
                // Send a GET request to the API. 
                // "await" suspends the method execution without blocking the UI thread until the response arrives.
                HttpResponseMessage response = await _httpClient.GetAsync(ApiUrl);

                // Ensure the response status code indicates success (e.g., 200 OK)
                if (response.IsSuccessStatusCode)
                {
                    // Read the response content as a raw JSON string
                    string jsonString = await response.Content.ReadAsStringAsync();

                    // Deserialize the JSON string into a strongly-typed C# List of CurrencyRate objects
                    List<CurrencyRate>? rates = JsonSerializer.Deserialize<List<CurrencyRate>>(jsonString);

                    if (rates != null)
                    {
                        // Crucial detail: The NBU API doesn't include UAH itself in the list (since everything is relative to UAH).
                        // We manually inject UAH with a rate of 1.0 so the user can select it on either side!
                        rates.Add(new CurrencyRate
                        {
                            CurrencyCode = "UAH",
                            CurrencyName = "Українська гривня",
                            Rate = 1.0
                        });
                    }

                    return rates;
                }
            }
            catch (Exception ex)
            {
                // In production, you would log the exception (e.g., no internet, timeout, server down)
                System.Diagnostics.Debug.WriteLine($"Error fetching data: {ex.Message}");
            }

            // Return null if something went wrong, so the ViewModel can handle the error safely
            return null;
        }
    }
}