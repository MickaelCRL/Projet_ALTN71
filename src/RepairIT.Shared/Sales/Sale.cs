using System.ComponentModel.DataAnnotations;

namespace RepairIT.Shared.Sales;

public class Sale
{
    public Guid Id { get; init; } = Guid.NewGuid();
    public DateOnly SaleDate { get; init; } = DateOnly.FromDateTime(DateTime.Today);

    [Range(typeof(decimal), "0", "1000000")]
    public decimal Amount { get; set; }

    public Guid CustomerId { get; set; }
    public Guid UserId { get; set; }
    public Guid ComputerId { get; set; }
}
