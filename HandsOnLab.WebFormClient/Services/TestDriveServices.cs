using HandsOnLab.WebFormClient.Models;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Threading.Tasks;
using System.Web;

namespace HandsOnLab.WebFormClient.Services
{
    public class TestDriveServices
    {
        private HttpClient httpClient;

        public TestDriveServices(string token = "")
        {
            httpClient = new HttpClient();
            httpClient.BaseAddress = new Uri("https://localhost:7265");
            httpClient.DefaultRequestHeaders.Authorization =
                new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);
        }

        public async Task<List<TestDrive>> GetTestDrives()
        {
            var response = await httpClient.GetAsync("/api/TestDrive");
            response.EnsureSuccessStatusCode();
            var json = await response.Content.ReadAsStringAsync();
            return JsonConvert.DeserializeObject<List<TestDrive>>(json);
        }

        public async Task<TestDrive> GetTestDriveById(int id)
        {
            var response = await httpClient.GetAsync($"/api/TestDrive/{id}");
            response.EnsureSuccessStatusCode();
            var json = await response.Content.ReadAsStringAsync();
            return JsonConvert.DeserializeObject<TestDrive>(json);
        }

        public async Task<TestDrive> CreateTestDrive(TestDrive testDrive)
        {
            var json = JsonConvert.SerializeObject(testDrive);
            var content = new StringContent(json, System.Text.Encoding.UTF8, "application/json");
            var response = await httpClient.PostAsync("/api/TestDrive", content);
            response.EnsureSuccessStatusCode();
            var responseBody = await response.Content.ReadAsStringAsync();
            return JsonConvert.DeserializeObject<TestDrive>(responseBody);
        }

        public async Task<TestDrive> CreateTestDrive(TestDriveInsert testDriveInsert)
        {
            var json = JsonConvert.SerializeObject(testDriveInsert);
            var content = new StringContent(json, System.Text.Encoding.UTF8, "application/json");
            var response = await httpClient.PostAsync("/api/TestDrive", content);
            response.EnsureSuccessStatusCode();
            var responseBody = await response.Content.ReadAsStringAsync();
            return JsonConvert.DeserializeObject<TestDrive>(responseBody);
        }
    }

}