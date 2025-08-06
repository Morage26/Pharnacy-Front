using Microsoft.EntityFrameworkCore;

namespace PharmacyPanel.Models
{
    public class PanelContext : DbContext
    {
        public PanelContext(DbContextOptions<PanelContext> options)
            : base(options)
        {
        }

        public DbSet<Medicine> Medicines { get; set; }
        public DbSet<CustomerLoan> CustomerLoans { get; set; }
    }
}