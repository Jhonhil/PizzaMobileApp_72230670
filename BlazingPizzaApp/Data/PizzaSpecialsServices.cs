using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Json;
using System.Threading.Tasks;
using BlazingPizzaApp.Model;

namespace BlazingPizzaApp.Data
{
    public class PizzaSpecialsServices : IPizzaSpecials
    {
        private readonly HttpClient _httpClient;

        public PizzaSpecialsServices(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<IEnumerable<PizzaSpecial>> GetPizzaSpecialsAsync()
        {
            if (Connectivity.Current.NetworkAccess != NetworkAccess.Internet)
            {
                await ShowAlertAsync("Network Error", "No network connectivity. Skipping pizza specials request.", "OK");
                return new List<PizzaSpecial>();
            }

            try
            {
                var specials = await _httpClient.GetFromJsonAsync<List<PizzaSpecial>>("specials");
                return specials ?? new List<PizzaSpecial>();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error retrieving pizza specials: {ex.Message}");
                throw;
            }
        }

        public async Task<int> PlaceOrderAsync(Order order)
        {
            if (Connectivity.Current.NetworkAccess != NetworkAccess.Internet)
            {
                await ShowAlertAsync("Network Error", "No network connectivity. Cannot place order.", "OK");
                throw new InvalidOperationException("No network connectivity.");
            }

            var response = await _httpClient.PostAsJsonAsync("orders", order);
            response.EnsureSuccessStatusCode();
            return await response.Content.ReadFromJsonAsync<int>();
        }

        private static async Task ShowAlertAsync(string title, string message, string cancel)
        {
            var page = Application.Current?.Windows.FirstOrDefault()?.Page;
            if (page is not null)
            {
                await page.DisplayAlertAsync(title, message, cancel);
            }
        }
    }
}