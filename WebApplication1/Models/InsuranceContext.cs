using System.Data.Entity;

namespace WebApplication1.Models
{
    public class InsuranceContext : DbContext
    {
        public DbSet<Insuree> Insurees { get; set; }
    }
}