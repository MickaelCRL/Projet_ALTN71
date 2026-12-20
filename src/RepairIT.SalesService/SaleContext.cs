using Microsoft.EntityFrameworkCore;
using RepairIT.Shared.Sales;

namespace RepairIT.SalesService;

public class SaleContext(DbContextOptions<SaleContext> options) : DbContext(options)
{
    public virtual DbSet<Sale> Sales { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Sale>().HasKey(s => s.Id);
    }
}
