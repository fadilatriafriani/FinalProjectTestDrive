using HandsOnLab.WebFormClient.Models;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;

namespace HandsOnLab.WebFormClient.Services
{
    public class CarServices
    {
        private HttpClient httpClient;

        public CarServices(string token = "")
        {
            httpClient = new HttpClient();
            httpClient.BaseAddress = new Uri("https://localhost:7265");
            httpClient.DefaultRequestHeaders.Authorization =
                new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);
        }

        public async Task<List<Car>> GetCars()
        {
            var response = await httpClient.GetAsync("/api/Car");
            response.EnsureSuccessStatusCode();
            var json = await response.Content.ReadAsStringAsync();
            return JsonConvert.DeserializeObject<List<Car>>(json);
        }

        public async Task<Car> GetCarById(int id)
        {
            var response = await httpClient.GetAsync($"/api/Car/{id}");
            response.EnsureSuccessStatusCode();
            var json = await response.Content.ReadAsStringAsync();
            return JsonConvert.DeserializeObject<Car>(json);
        }
    }
}
