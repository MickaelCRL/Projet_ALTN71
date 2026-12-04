using Microsoft.EntityFrameworkCore;
using RepairIT.Shared.Repairs;
using RepairIT.Shared.Results;

namespace RepairIT.RepairService.Services;

public class RepairService(RepairContext context) : IRepairService
{
    public async Task<Result<IEnumerable<Repair>>> GetAllAsync()
    {
        var repairs = await context.Repairs.ToListAsync();
        return Result.Success<IEnumerable<Repair>>(repairs);
    }

    public async Task<Result<Repair>> GetByIdAsync(Guid id)
    {
        var repair = await context.Repairs.FirstOrDefaultAsync(r => r.Id == id);
        if (repair == null)
        {
            return RepairErrors.CouldNotFindRepairById;
        }

        return repair;
    }

    public async Task<Result<Repair>> AddAsync(Repair repair)
    {
        context.Repairs.Add(repair);
        await context.SaveChangesAsync();

        return repair;
    }

    public async Task<Result<Repair>> CloseAsync(Guid id)
    {
        var repair = await context.Repairs.FirstOrDefaultAsync(r => r.Id == id);
        if (repair == null)
        {
            return RepairErrors.CouldNotFindRepairById;
        }

        if (repair.IsClosed)
        {
            return RepairErrors.RepairAlreadyClosed;
        }

        repair.Close();
        await context.SaveChangesAsync();

        return repair;
    }
}
