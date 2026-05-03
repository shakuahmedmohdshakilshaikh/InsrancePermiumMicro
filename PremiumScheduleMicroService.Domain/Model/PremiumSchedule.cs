using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PremiumScheduleMicroService.Domain.Model
{
    public class PremiumSchedule
    {
        [Key]
        public int PremiumScheduleId { get; set; }

        // PolicyId comes from Policy Service later
        [Required]
        public int PolicyId { get; set; }

        // Optional: to know premium belongs to which user
     
        //public int? UserId { get; set; }

        [Required]
        public DateTime DueDate { get; set; }

        [Required]
        [Column(TypeName = "decimal(18,2)")]
        public decimal Amount { get; set; }

        public bool IsPaid { get; set; } = false;

        public DateTime? PaidDate { get; set; }

        [StringLength(50)]
        public string Status { get; set; } = "Pending";
        // Pending / Paid / Overdue

        public int? PaymentId { get; set; }

        [StringLength(500)]
        public string? Remarks { get; set; }
    }
}
