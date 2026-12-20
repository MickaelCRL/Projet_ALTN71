using RepairIT.Shared.Sales;

namespace RepairIT.SalesService;

public static class SaleSeed
{
    private static readonly Guid DellXps = Guid.Parse("10000000-0000-0000-0000-000000000001");
    private static readonly Guid LenovoThinkPad = Guid.Parse(
        "10000000-0000-0000-0000-000000000002"
    );
    private static readonly Guid HpEliteDesk = Guid.Parse("10000000-0000-0000-0000-000000000003");
    private static readonly Guid DellPowerEdge = Guid.Parse("10000000-0000-0000-0000-000000000004");

    private static readonly Guid Hugo = Guid.Parse("30000000-0000-0000-0000-000000000001");
    private static readonly Guid Chloe = Guid.Parse("30000000-0000-0000-0000-000000000002");
    private static readonly Guid Nathan = Guid.Parse("30000000-0000-0000-0000-000000000003");

    private static readonly Guid Lucas = Guid.Parse("20000000-0000-0000-0000-000000000002");
    private static readonly Guid Emma = Guid.Parse("20000000-0000-0000-0000-000000000003");

    public static List<Sale> Sales() =>
        [
            Create(new DateOnly(2026, 10, 3), 1299m, Hugo, Lucas, DellXps),
            Create(new DateOnly(2026, 10, 17), 899m, Chloe, Emma, HpEliteDesk),
            Create(new DateOnly(2026, 11, 5), 1299m, Nathan, Lucas, DellXps),
            Create(new DateOnly(2026, 11, 21), 1499m, Hugo, Emma, LenovoThinkPad),
            Create(new DateOnly(2026, 12, 2), 1899m, Chloe, Lucas, DellPowerEdge),
            Create(new DateOnly(2026, 12, 9), 1299m, Nathan, Emma, DellXps),
        ];

    private static Sale Create(
        DateOnly saleDate,
        decimal amount,
        Guid customerId,
        Guid userId,
        Guid computerId
    ) =>
        new()
        {
            SaleDate = saleDate,
            Amount = amount,
            CustomerId = customerId,
            UserId = userId,
            ComputerId = computerId,
        };
}
