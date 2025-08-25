using HandsOnLab.ASPCoreClient.Models;
using System.Text.Json;

namespace HandsOnLab.ASPCoreClient.Services
{
    public class DealerCarService : IDealerCarService
    {
        private readonly HttpClient _httpClient;

        public DealerCarService(HttpClient httpClient)
        {
            _httpClient = httpClient ?? throw new ArgumentNullException(nameof(httpClient));
            _httpClient.BaseAddress = new Uri("https://localhost:7265/");
        }

        public async Task<IEnumerable<DealerCar>> GetDealerCarsAsync(string token = "")
        {
            if (!string.IsNullOrEmpty(token))
            {
                _httpClient.DefaultRequestHeaders.Authorization =
                    new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);
            }
            else
            {
                _httpClient.DefaultRequestHeaders.Authorization = null;
            }

            var response = await _httpClient.GetAsync("api/DealerCar");
            if (response.IsSuccessStatusCode)
            {
                var data = await response.Content.ReadAsStringAsync();
                var dealerCars = JsonSerializer.Deserialize<IEnumerable<DealerCar>>(data, new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });
                return dealerCars ?? Enumerable.Empty<DealerCar>();
            }

            throw new HttpRequestException($"Error fetching dealer cars: {response.ReasonPhrase}");
        }

        public async Task<DealerCar> GetDealerCarByIdAsync(int id, string token = "")
        {
            if (!string.IsNullOrEmpty(token))
            {
                _httpClient.DefaultRequestHeaders.Authorization =
                    new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);
            }
            else
            {
                _httpClient.DefaultRequestHeaders.Authorization = null;
            }

            var response = await _httpClient.GetAsync($"api/DealerCar/{id}");
            if (response.IsSuccessStatusCode)
            {
                var data = await response.Content.ReadAsStringAsync();
                var dealerCar = JsonSerializer.Deserialize<DealerCar>(data, new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });
                return dealerCar ?? throw new ArgumentException($"DealerCar ID {id} not found.");
            }

            throw new HttpRequestException($"Error fetching dealer car: {response.ReasonPhrase}");
        }
    }
}
