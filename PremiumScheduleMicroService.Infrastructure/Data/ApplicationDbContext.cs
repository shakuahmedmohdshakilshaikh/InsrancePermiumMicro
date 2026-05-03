using Microsoft.EntityFrameworkCore;
using PremiumScheduleMicroService.Domain.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PremiumScheduleMicroService.Infrastructure.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

        public DbSet<PremiumSchedule> PremiumSchedules { get; set; }
    
}
}
