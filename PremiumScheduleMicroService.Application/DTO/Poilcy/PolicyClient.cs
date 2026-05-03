using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Json;
using System.Text;
using System.Threading.Tasks;

namespace PremiumScheduleMicroService.Application.DTO.Poilcy
{
    public  class PolicyClient
    {
        HttpClient client;

        public PolicyClient(HttpClient client)
        {
            this.client = client;
            
        }

        public async Task<PolicyDTO?> GetPolicy(int policyId)
        {
            var response = await client.GetAsync($"api/v1/policy/{policyId}");

            if (!response.IsSuccessStatusCode)
                return null;

            var result = await response.Content.ReadFromJsonAsync<ApiResponse<PolicyDTO>>();

            return result?.Data;
        }
    }
}
