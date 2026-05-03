using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PremiumScheduleMicroService.Application.DTO
{
    public class PremiumScheduleResponseDTO
    {
   
        public int PremiumScheduleId { get; set; }

        
        public int PolicyId { get; set; }

        public string? CustomerName { get; set; }

        public string? PolicyNumber { get; set; }

        public string? policyTypeName { get; set; }


        public DateTime DueDate { get; set; }

        
        public decimal Amount { get; set; }

        public bool IsPaid { get; set; } = false;

        public DateTime? PaidDate { get; set; }

       
        public string Status { get; set; } = "Pending";
        // Pending / Paid / Overdue

        public int? PaymentId { get; set; }

      
        public string? Remarks { get; set; }

    }
}
