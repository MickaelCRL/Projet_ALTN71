using RepairIT.Shared.Results;

namespace RepairIT.Shared.Repairs;

public static class RepairErrors
{
    public static readonly Error CouldNotFindRepairById = new(
        "CouldNotFindRepairById",
        "Could not find repair by id."
    );

    public static readonly Error RepairAlreadyClosed = new(
        "RepairAlreadyClosed",
        "This repair is already closed."
    );
}
