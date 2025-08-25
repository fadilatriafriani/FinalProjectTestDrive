using HandsOnLab.WebFormClient.Models;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading.Tasks;

namespace HandsOnLab.WebFormClient.Services
{
    public class DealerCarServices
    {
        private readonly HttpClient _httpClient;
        private const string BaseUrl = "https://localhost:7265";

        public DealerCarServices()
        {
            _httpClient = new HttpClient();
        }

        public async Task<List<DealerCar>> GetCarsByDealerId(int dealerId)
        {
            var response = await _httpClient.GetAsync($"{BaseUrl}/api/DealerCar/ByDealer/{dealerId}");

            if (!response.IsSuccessStatusCode)
                return new List<DealerCar>();

            var json = await response.Content.ReadAsStringAsync();
            return JsonConvert.DeserializeObject<List<DealerCar>>(json);
        }
    }
}
