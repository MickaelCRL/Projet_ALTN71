using RepairIT.Shared.Customers;
using RepairIT.Shared.Results;

namespace RepairIT.CustomerService.Services;

public interface ICustomerService
{
    Task<Result<IEnumerable<Customer>>> GetAllAsync();
    Task<Result<Customer>> GetByIdAsync(Guid id);
    Task<Result<Customer>> AddAsync(Customer customer);
    Task<Result<Customer>> UpdateAsync(Guid id, Customer customer);
    Task<Result<string>> ExportToCsvAsync();
}
