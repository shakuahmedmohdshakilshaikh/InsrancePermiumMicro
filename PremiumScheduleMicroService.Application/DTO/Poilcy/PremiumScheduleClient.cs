using PremiumScheduleMicroService.Domain.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Json;
using System.Text;
using System.Threading.Tasks;

namespace PremiumScheduleMicroService.Application.DTO.Poilcy
{
    public class PremiumScheduleClient
    {
        private readonly HttpClient client;
        public PremiumScheduleClient(HttpClient client)
        {

            this.client = client;

        }

        public string GenerateSchedule(GeneratePremiumScheduleDTO dto)
        {
            var response = client.PostAsJsonAsync("api/PremiumSchedule/generate", dto).Result;

            if (!response.IsSuccessStatusCode)
            {
                var error = response.Content.ReadAsStringAsync().Result;
                throw new Exception("Premium schedule generation failed: " + error);

            }

            return "Premium schedule generated successfully";
        }
    }
}
