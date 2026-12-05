using AutoFixture.Xunit2;
using Microsoft.EntityFrameworkCore;
using Moq;
using Moq.EntityFrameworkCore;
using RepairIT.Shared.Customers;
using Shouldly;

namespace RepairIT.CustomerService.Tests;

public class CustomerServiceTests
{
    private readonly Mock<CustomerContext> _customerContextMock;
    private readonly Services.CustomerService _customerService;

    public CustomerServiceTests()
    {
        _customerContextMock = new Mock<CustomerContext>(new DbContextOptions<CustomerContext>());
        _customerService = new Services.CustomerService(_customerContextMock.Object);
    }

    #region GetAll

    [Theory, AutoData]
    public async Task GetAllAsync_CustomersExist_ReturnAllCustomers(List<Customer> customers)
    {
        // Arrange
        _customerContextMock.Setup(c => c.Customers).ReturnsDbSet(customers);

        // Act
        var result = await _customerService.GetAllAsync();

        // Assert
        result.IsSuccess.ShouldBeTrue();
        result.Value.ShouldBe(customers);
    }

    #endregion

    #region GetById

    [Theory, AutoData]
    public async Task GetByIdAsync_CustomerExist_ReturnCustomer(Customer customer)
    {
        // Arrange
        _customerContextMock.Setup(c => c.Customers).ReturnsDbSet([customer]);

        // Act
        var result = await _customerService.GetByIdAsync(customer.Id);

        // Assert
        result.IsSuccess.ShouldBeTrue();
        result.Value.ShouldBe(customer);
    }

    [Theory, AutoData]
    public async Task GetByIdAsync_CustomerNotExist_ReturnFailure(Guid id)
    {
        // Arrange
        _customerContextMock.Setup(c => c.Customers).ReturnsDbSet([]);

        // Act
        var result = await _customerService.GetByIdAsync(id);

        // Assert
        result.IsSuccess.ShouldBeFalse();
        result.Error.ShouldBe(CustomerErrors.CouldNotFindCustomerById);
    }

    #endregion

    #region Add

    [Theory, AutoData]
    public async Task AddAsync_ValidCustomer_CreateCustomer(Customer customer)
    {
        // Arrange
        _customerContextMock.Setup(c => c.Customers.Add(It.IsAny<Customer>()));

        // Act
        var result = await _customerService.AddAsync(customer);

        // Assert
        _customerContextMock.Verify(c => c.Customers.Add(customer), Times.Once);
        _customerContextMock.Verify(c => c.SaveChangesAsync(default), Times.Once);

        result.IsSuccess.ShouldBeTrue();
        result.Value.ShouldBe(customer);
    }

    #endregion

    #region Update

    [Theory, AutoData]
    public async Task UpdateAsync_CustomerExist_UpdateCustomer(
        Customer existingCustomer,
        Customer updatedCustomer
    )
    {
        // Arrange
        _customerContextMock.Setup(c => c.Customers).ReturnsDbSet([existingCustomer]);

        // Act
        var result = await _customerService.UpdateAsync(existingCustomer.Id, updatedCustomer);

        // Assert
        _customerContextMock.Verify(c => c.SaveChangesAsync(default), Times.Once);

        result.IsSuccess.ShouldBeTrue();
        result.Value.Id.ShouldBe(existingCustomer.Id);
        result.Value.LastName.ShouldBe(updatedCustomer.LastName);
        result.Value.PhoneNumber.ShouldBe(updatedCustomer.PhoneNumber);
        result.Value.PostalAddress.ShouldBe(updatedCustomer.PostalAddress);
    }

    [Theory, AutoData]
    public async Task UpdateAsync_CustomerNotExist_ReturnFailure(Guid id, Customer updatedCustomer)
    {
        // Arrange
        _customerContextMock.Setup(c => c.Customers).ReturnsDbSet([]);

        // Act
        var result = await _customerService.UpdateAsync(id, updatedCustomer);

        // Assert
        _customerContextMock.Verify(c => c.SaveChangesAsync(default), Times.Never);

        result.IsSuccess.ShouldBeFalse();
        result.Error.ShouldBe(CustomerErrors.CouldNotFindCustomerById);
    }

    #endregion

    #region ExportToCsv

    [Theory, AutoData]
    public async Task ExportToCsvAsync_CustomersExist_ReturnOneLinePerCustomer(
        List<Customer> customers
    )
    {
        // Arrange
        _customerContextMock.Setup(c => c.Customers).ReturnsDbSet(customers);

        // Act
        var result = await _customerService.ExportToCsvAsync();

        // Assert
        result.IsSuccess.ShouldBeTrue();

        var lines = result.Value.Split(Environment.NewLine, StringSplitOptions.RemoveEmptyEntries);
        lines.Length.ShouldBe(customers.Count + 1);
        lines[0].ShouldBe("Id;LastName;FirstName;PhoneNumber;PostalAddress");
        customers.ShouldAllBe(c => result.Value.Contains(c.Id.ToString()));
    }

    [Fact]
    public async Task ExportToCsvAsync_SpecialCharacters_EscapeFields()
    {
        // Arrange
        var customer = new Customer
        {
            LastName = "=HYPERLINK(\"http://evil\")",
            FirstName = "Jean;Paul",
            PhoneNumber = "+33612345678",
            PostalAddress = "1 rue \"Neuve\"\nParis",
        };
        _customerContextMock.Setup(c => c.Customers).ReturnsDbSet([customer]);

        // Act
        var result = await _customerService.ExportToCsvAsync();

        // Assert
        result.IsSuccess.ShouldBeTrue();
        result.Value.ShouldContain(
            $"{customer.Id};\"'=HYPERLINK(\"\"http://evil\"\")\";\"Jean;Paul\";'+33612345678;\"1 rue \"\"Neuve\"\"\nParis\""
        );
    }

    #endregion
}
