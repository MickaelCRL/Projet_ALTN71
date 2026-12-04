using Microsoft.EntityFrameworkCore;
using RepairIT.Shared.Customers;

namespace RepairIT.CustomerService;

public class CustomerContext(DbContextOptions<CustomerContext> options) : DbContext(options)
{
    public virtual DbSet<Customer> Customers { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Customer>().HasKey(c => c.Id);
    }
}
