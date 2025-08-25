using HandsOnLab.ASPCoreClient.Models;
using System.Text.Json;

namespace HandsOnLab.ASPCoreClient.Services
{
    public class CarService : ICarService
    {
        private readonly HttpClient _httpClient;

        public CarService(HttpClient httpClient)
        {
            _httpClient = httpClient ?? throw new ArgumentNullException(nameof(httpClient));
            _httpClient.BaseAddress = new Uri("https://localhost:7265/");
        }

        public async Task<IEnumerable<Car>> GetCarsAsync(string token = "")
        {
            _httpClient.DefaultRequestHeaders.Authorization =
                new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);

            var response = await _httpClient.GetAsync("api/Car");
            if (response.IsSuccessStatusCode)
            {
                var data = await response.Content.ReadAsStringAsync();
                var cars = JsonSerializer.Deserialize<IEnumerable<Car>>(data);
                return cars ?? Enumerable.Empty<Car>();
            }
            else
            {
                throw new HttpRequestException($"Error fetching cars: {response.ReasonPhrase}");
            }
        }

        public async Task<Car> GetCarByIdAsync(int id, string token = "")
        {
            // Tambahkan token jika ada
            if (!string.IsNullOrEmpty(token))
            {
                _httpClient.DefaultRequestHeaders.Authorization =
                    new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);
            }
            else
            {
                _httpClient.DefaultRequestHeaders.Authorization = null;
            }

            var response = await _httpClient.GetAsync($"api/Car/{id}");
            if (response.IsSuccessStatusCode)
            {
                var data = await response.Content.ReadAsStringAsync();
                var car = JsonSerializer.Deserialize<Car>(data);
                if (car == null)
                {
                    throw new ArgumentException($"Car id: {id} not found");
                }
                return car;
            }
            else
            {
                throw new HttpRequestException($"Error fetching car: {response.ReasonPhrase}");
            }
        }
    }
}
