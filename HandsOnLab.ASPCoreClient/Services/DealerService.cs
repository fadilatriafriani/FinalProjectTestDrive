using HandsOnLab.ASPCoreClient.Models;
using System.Text.Json;

namespace HandsOnLab.ASPCoreClient.Services
{
    public class DealerService : IDealerService
    {
        private readonly HttpClient _httpClient;

        public DealerService(HttpClient httpClient)
        {
            _httpClient = httpClient ?? throw new ArgumentNullException(nameof(httpClient));
            _httpClient.BaseAddress = new Uri("https://localhost:7265/");
        }

        public async Task<IEnumerable<Dealer>> GetDealersAsync(string token = "")
        {
            _httpClient.DefaultRequestHeaders.Authorization =
                new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);

            var response = await _httpClient.GetAsync("api/Dealer");
            if (response.IsSuccessStatusCode)
            {
                var data = await response.Content.ReadAsStringAsync();
                var dealers = JsonSerializer.Deserialize<IEnumerable<Dealer>>(data);
                return dealers ?? Enumerable.Empty<Dealer>();
            }
            else
            {
                throw new HttpRequestException($"Error fetching dealers: {response.ReasonPhrase}");
            }
        }

        public async Task<Dealer> GetDealerByIdAsync(int id, string token = "") // ✅ Tambah token
        {
            // Set token jika ada
            if (!string.IsNullOrEmpty(token))
            {
                _httpClient.DefaultRequestHeaders.Authorization =
                    new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);
            }
            else
            {
                _httpClient.DefaultRequestHeaders.Authorization = null;
            }

            var response = await _httpClient.GetAsync($"api/Dealer/{id}");
            if (response.IsSuccessStatusCode)
            {
                var data = await response.Content.ReadAsStringAsync();
                var dealer = JsonSerializer.Deserialize<Dealer>(data);
                if (dealer == null)
                {
                    throw new ArgumentException($"Dealer id: {id} not found");
                }
                return dealer;
            }
            else
            {
                throw new HttpRequestException($"Error fetching dealer: {response.ReasonPhrase}");
            }
        }
    }
}
