using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PremiumScheduleMicroService.Application.DTO.Poilcy
{
    public class GeneratePremiumScheduleDTO
    {
        public int PolicyId { get; set; }

        public decimal PremiumAmount { get; set; }

        public int NumberOfInstallments { get; set; } = 12;

        public DateOnly StartedDate { get; set; }

       
    }
}
