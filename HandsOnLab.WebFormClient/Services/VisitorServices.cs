using HandsOnLab.WebFormClient.Models;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;

namespace HandsOnLab.WebFormClient.Services
{
    public class VisitorServices
    {
        private HttpClient httpClient;

        public VisitorServices(string token = "")
        {
            httpClient = new HttpClient();
            httpClient.BaseAddress = new Uri("https://localhost:7265");
            httpClient.DefaultRequestHeaders.Authorization =
                new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);
        }

        public async Task<Visitor> CreateVisitor(VisitorInsert visitor)
        {
            var json = JsonConvert.SerializeObject(visitor);
            var content = new StringContent(json, Encoding.UTF8, "application/json");
            var response = await httpClient.PostAsync("/api/Visitor", content);
            response.EnsureSuccessStatusCode();
            var responseBody = await response.Content.ReadAsStringAsync();
            return JsonConvert.DeserializeObject<Visitor>(responseBody);
        }

        public async Task<List<Visitor>> GetVisitors()
        {
            var response = await httpClient.GetAsync("/api/Visitor");
            response.EnsureSuccessStatusCode();
            var json = await response.Content.ReadAsStringAsync();
            return JsonConvert.DeserializeObject<List<Visitor>>(json);
        }
    }
}
