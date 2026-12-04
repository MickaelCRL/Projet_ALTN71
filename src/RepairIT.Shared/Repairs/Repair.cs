using System.ComponentModel.DataAnnotations;

namespace RepairIT.Shared.Repairs;

public class Repair
{
    public Guid Id { get; init; } = Guid.NewGuid();
    public DateOnly DropOffDate { get; init; } = DateOnly.FromDateTime(DateTime.Today);
    public DateOnly? ClosingDate { get; private set; }
    public RepairStatus Status { get; private set; } = RepairStatus.Pending;

    [EnumDataType(typeof(RepairType))]
    public RepairType Type { get; set; }

    [Range(typeof(decimal), "0", "100000")]
    public decimal Amount { get; set; }

    public Guid CustomerId { get; set; }
    public Guid ComputerId { get; set; }
    public Guid UserId { get; set; }

    public bool IsClosed => ClosingDate != null;

    public void Close()
    {
        Status = RepairStatus.Completed;
        ClosingDate = DateOnly.FromDateTime(DateTime.Today);
    }
}
