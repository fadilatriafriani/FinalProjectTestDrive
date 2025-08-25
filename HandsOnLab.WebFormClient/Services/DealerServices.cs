using HandsOnLab.WebFormClient.Models;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;

namespace HandsOnLab.WebFormClient.Services
{
    public class DealerServices
    {
        private HttpClient httpClient;

        public DealerServices(string token = "")
        {
            httpClient = new HttpClient();
            httpClient.BaseAddress = new Uri("https://localhost:7265");
            httpClient.DefaultRequestHeaders.Authorization =
                new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);
        }

        public async Task<List<Dealer>> GetDealers()
        {
            var response = await httpClient.GetAsync("/api/Dealer");
            response.EnsureSuccessStatusCode();
            var json = await response.Content.ReadAsStringAsync();
            return JsonConvert.DeserializeObject<List<Dealer>>(json);
        }

        public async Task<List<DealerCar>> GetDealerCars(int dealerId)
        {
            var response = await httpClient.GetAsync($"/api/Dealer/{dealerId}/Cars");
            response.EnsureSuccessStatusCode();
            var json = await response.Content.ReadAsStringAsync();
            return JsonConvert.DeserializeObject<List<DealerCar>>(json);
        }
    }
}
