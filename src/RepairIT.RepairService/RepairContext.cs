using Microsoft.EntityFrameworkCore;
using RepairIT.Shared.Repairs;

namespace RepairIT.RepairService;

public class RepairContext(DbContextOptions<RepairContext> options) : DbContext(options)
{
    public virtual DbSet<Repair> Repairs { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Repair>().HasKey(r => r.Id);

        modelBuilder.Entity<Repair>().Property(r => r.Status).HasConversion<string>();

        modelBuilder.Entity<Repair>().Property(r => r.Type).HasConversion<string>();
    }
}
