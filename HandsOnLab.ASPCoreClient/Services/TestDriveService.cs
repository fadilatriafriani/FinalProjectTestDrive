using HandsOnLab.ASPCoreClient.Models;
using System.Text.Json;

namespace HandsOnLab.ASPCoreClient.Services
{
    public class TestDriveService : ITestDriveService
    {
        private readonly HttpClient _httpClient;

        public TestDriveService(HttpClient httpClient)
        {
            _httpClient = httpClient ?? throw new ArgumentNullException(nameof(httpClient));
            _httpClient.BaseAddress = new Uri("https://localhost:7265/");
        }

        public async Task<IEnumerable<TestDrive>> GetTestDrivesAsync(string token = "")
        {
            _httpClient.DefaultRequestHeaders.Authorization =
                new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);

            var response = await _httpClient.GetAsync("api/TestDrive");
            if (response.IsSuccessStatusCode)
            {
                var data = await response.Content.ReadAsStringAsync();
                var testDrives = JsonSerializer.Deserialize<IEnumerable<TestDrive>>(data, new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });

                return testDrives ?? Enumerable.Empty<TestDrive>();
            }

            throw new HttpRequestException($"Error fetching test drives: {response.ReasonPhrase}");
        }

        public async Task<TestDrive> GetTestDriveByIdAsync(int id, string token = "")
        {
            _httpClient.DefaultRequestHeaders.Authorization =
                new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);

            var response = await _httpClient.GetAsync($"api/TestDrive/{id}");
            if (response.IsSuccessStatusCode)
            {
                var data = await response.Content.ReadAsStringAsync();
                var testDrive = JsonSerializer.Deserialize<TestDrive>(data, new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });

                if (testDrive == null)
                    throw new ArgumentException($"Test drive ID: {id} not found.");

                return testDrive;
            }

            throw new HttpRequestException($"Error fetching test drive: {response.ReasonPhrase}");
        }

        public async Task<bool> UpdateTestDriveStatusAsync(int id, string newStatus, string token = "")
        {
            _httpClient.DefaultRequestHeaders.Authorization = null; // reset dulu
            if (!string.IsNullOrEmpty(token))
            {
                _httpClient.DefaultRequestHeaders.Authorization =
                    new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);
            }

            var content = new StringContent($"\"{newStatus}\"", System.Text.Encoding.UTF8, "application/json");
            var response = await _httpClient.PutAsync($"api/TestDrive/{id}/status", content);

            if (!response.IsSuccessStatusCode)
            {
                var errorMsg = await response.Content.ReadAsStringAsync();
                throw new Exception($"Failed to update status: {response.StatusCode} - {errorMsg}");
            }

            return response.IsSuccessStatusCode;
        }
    }
}
