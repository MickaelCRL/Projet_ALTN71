using RepairIT.Shared.Results;

namespace RepairIT.Shared.Sales;

public static class SaleErrors
{
    public static readonly Error CouldNotFindSaleById = new(
        "CouldNotFindSaleById",
        "Could not find sale by id."
    );
}
