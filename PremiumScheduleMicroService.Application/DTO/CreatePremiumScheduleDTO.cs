using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PremiumScheduleMicroService.Application.DTO
{
    public class CreatePremiumScheduleDTO
    {
        
        public int PolicyId { get; set; }

       
 

      
        public DateTime DueDate { get; set; }

        
        public decimal Amount { get; set; }


        public string? Remarks { get; set; }

    }
}
