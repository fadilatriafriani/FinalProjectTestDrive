using HandsOnLab.ASPCoreClient.Models;
using System.Text.Json;

namespace HandsOnLab.ASPCoreClient.Services
{
    public class VisitorService : IVisitorService
    {
        private readonly HttpClient _httpClient;

        public VisitorService(HttpClient httpClient)
        {
            _httpClient = httpClient;
            _httpClient.BaseAddress = new Uri("https://localhost:7265/");
        }

        public async Task<IEnumerable<Visitor>> GetVisitorsAsync(string token = "")
        {
            _httpClient.DefaultRequestHeaders.Authorization =
                new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);

            var response = await _httpClient.GetAsync("api/Visitor");
            response.EnsureSuccessStatusCode();

            var data = await response.Content.ReadAsStringAsync();
            return JsonSerializer.Deserialize<IEnumerable<Visitor>>(data, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            }) ?? Enumerable.Empty<Visitor>();
        }

        public async Task<Visitor> GetVisitorByIdAsync(int id, string token = "")
        {
            _httpClient.DefaultRequestHeaders.Authorization =
                new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);

            var response = await _httpClient.GetAsync($"api/Visitor/{id}");
            response.EnsureSuccessStatusCode();

            var data = await response.Content.ReadAsStringAsync();
            var visitor = JsonSerializer.Deserialize<Visitor>(data, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });

            if (visitor == null)
                throw new ArgumentException($"Visitor ID: {id} not found.");

            return visitor;
        }
    }

}

