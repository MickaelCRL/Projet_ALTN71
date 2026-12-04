using RepairIT.Shared.Results;

namespace RepairIT.Shared.Customers;

public static class CustomerErrors
{
    public static readonly Error CouldNotFindCustomerById = new(
        "CouldNotFindCustomerById",
        "Could not find customer by id."
    );
}
