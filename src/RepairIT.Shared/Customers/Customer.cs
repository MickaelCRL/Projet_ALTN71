using System.ComponentModel.DataAnnotations;

namespace RepairIT.Shared.Customers;

public class Customer
{
    public Guid Id { get; init; } = Guid.NewGuid();

    [Required, MaxLength(100)]
    public string LastName { get; set; } = string.Empty;

    [Required, MaxLength(100)]
    public string FirstName { get; set; } = string.Empty;

    [Required, Phone, MaxLength(20)]
    public string PhoneNumber { get; set; } = string.Empty;

    [Required, MaxLength(250)]
    public string PostalAddress { get; set; } = string.Empty;

    public void UpdateDetails(Customer customer)
    {
        LastName = customer.LastName;
        FirstName = customer.FirstName;
        PhoneNumber = customer.PhoneNumber;
        PostalAddress = customer.PostalAddress;
    }
}
