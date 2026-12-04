using RepairIT.Shared.Repairs;
using RepairIT.Shared.Results;

namespace RepairIT.RepairService.Services;

public interface IRepairService
{
    Task<Result<IEnumerable<Repair>>> GetAllAsync();
    Task<Result<Repair>> GetByIdAsync(Guid id);
    Task<Result<Repair>> AddAsync(Repair repair);
    Task<Result<Repair>> CloseAsync(Guid id);
}
