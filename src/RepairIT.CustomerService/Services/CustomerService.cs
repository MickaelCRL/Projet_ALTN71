using System.Text;
using Microsoft.EntityFrameworkCore;
using RepairIT.Shared.Customers;
using RepairIT.Shared.Results;

namespace RepairIT.CustomerService.Services;

public class CustomerService(CustomerContext context) : ICustomerService
{
    private const string CsvHeader = "Id;LastName;FirstName;PhoneNumber;PostalAddress";

    public async Task<Result<IEnumerable<Customer>>> GetAllAsync()
    {
        var customers = await context.Customers.ToListAsync();
        return Result.Success<IEnumerable<Customer>>(customers);
    }

    public async Task<Result<Customer>> GetByIdAsync(Guid id)
    {
        var customer = await context.Customers.FirstOrDefaultAsync(c => c.Id == id);
        if (customer == null)
        {
            return CustomerErrors.CouldNotFindCustomerById;
        }

        return customer;
    }

    public async Task<Result<Customer>> AddAsync(Customer customer)
    {
        context.Customers.Add(customer);
        await context.SaveChangesAsync();

        return customer;
    }

    public async Task<Result<Customer>> UpdateAsync(Guid id, Customer updatedCustomer)
    {
        var existing = await context.Customers.FirstOrDefaultAsync(c => c.Id == id);
        if (existing == null)
        {
            return CustomerErrors.CouldNotFindCustomerById;
        }

        existing.UpdateDetails(updatedCustomer);
        await context.SaveChangesAsync();

        return existing;
    }

    public async Task<Result<string>> ExportToCsvAsync()
    {
        var customers = await context.Customers.OrderBy(c => c.LastName).ToListAsync();

        var csv = new StringBuilder().AppendLine(CsvHeader);
        foreach (var customer in customers)
        {
            csv.AppendLine(
                string.Join(
                    ';',
                    customer.Id,
                    ToCsvField(customer.LastName),
                    ToCsvField(customer.FirstName),
                    ToCsvField(customer.PhoneNumber),
                    ToCsvField(customer.PostalAddress)
                )
            );
        }

        return csv.ToString();
    }

    private static string ToCsvField(string value)
    {
        // A leading quote stops Excel from running the cell as a formula
        if (value.Length > 0 && "=+-@\t\r".Contains(value[0]))
        {
            value = "'" + value;
        }

        if (value.IndexOfAny([';', '"', '\r', '\n']) >= 0)
        {
            value = $"\"{value.Replace("\"", "\"\"")}\"";
        }

        return value;
    }
}
