using System.Text;
using AutoFixture.Xunit2;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using RepairIT.CustomerService.Controllers;
using RepairIT.CustomerService.Services;
using RepairIT.Shared.Customers;
using RepairIT.Shared.Results;
using Shouldly;

namespace RepairIT.CustomerService.Tests;

public class CustomersControllerTests
{
    private readonly Mock<ICustomerService> _customerServiceMock;
    private readonly CustomersController _customersController;

    public CustomersControllerTests()
    {
        _customerServiceMock = new Mock<ICustomerService>();
        _customersController = new CustomersController(
            _customerServiceMock.Object,
            NullLogger<CustomersController>.Instance
        );
    }

    #region GetAll

    [Theory, AutoData]
    public async Task GetAll_CustomersExist_ReturnOk(List<Customer> customers)
    {
        // Arrange
        _customerServiceMock
            .Setup(s => s.GetAllAsync())
            .ReturnsAsync(Result.Success<IEnumerable<Customer>>(customers));

        // Act
        var response = await _customersController.GetAll();

        // Assert
        var okResult = response.Result.ShouldBeOfType<OkObjectResult>();
        okResult.Value.ShouldBe(customers);
    }

    #endregion

    #region GetById

    [Theory, AutoData]
    public async Task GetById_CustomerExist_ReturnOk(Customer customer)
    {
        // Arrange
        _customerServiceMock.Setup(s => s.GetByIdAsync(customer.Id)).ReturnsAsync(customer);

        // Act
        var response = await _customersController.GetById(customer.Id);

        // Assert
        var okResult = response.Result.ShouldBeOfType<OkObjectResult>();
        okResult.Value.ShouldBe(customer);
    }

    [Theory, AutoData]
    public async Task GetById_CustomerNotExist_ReturnNotFound(Guid id)
    {
        // Arrange
        _customerServiceMock
            .Setup(s => s.GetByIdAsync(id))
            .ReturnsAsync(CustomerErrors.CouldNotFindCustomerById);

        // Act
        var response = await _customersController.GetById(id);

        // Assert
        response.Result.ShouldBeOfType<NotFoundResult>();
    }

    #endregion

    #region Add

    [Theory, AutoData]
    public async Task Add_NewCustomer_ReturnCreated(Customer customer)
    {
        // Arrange
        _customerServiceMock.Setup(s => s.AddAsync(customer)).ReturnsAsync(customer);

        // Act
        var response = await _customersController.Add(customer);

        // Assert
        var createdResult = response.Result.ShouldBeOfType<CreatedAtActionResult>();
        createdResult.ActionName.ShouldBe(nameof(CustomersController.GetById));
        createdResult.Value.ShouldBe(customer);
    }

    #endregion

    #region Update

    [Theory, AutoData]
    public async Task Update_CustomerExist_ReturnOk(Customer customer)
    {
        // Arrange
        _customerServiceMock
            .Setup(s => s.UpdateAsync(customer.Id, customer))
            .ReturnsAsync(customer);

        // Act
        var response = await _customersController.Update(customer.Id, customer);

        // Assert
        var okResult = response.Result.ShouldBeOfType<OkObjectResult>();
        okResult.Value.ShouldBe(customer);
    }

    [Theory, AutoData]
    public async Task Update_CustomerNotExist_ReturnNotFound(Customer customer)
    {
        // Arrange
        _customerServiceMock
            .Setup(s => s.UpdateAsync(customer.Id, customer))
            .ReturnsAsync(CustomerErrors.CouldNotFindCustomerById);

        // Act
        var response = await _customersController.Update(customer.Id, customer);

        // Assert
        response.Result.ShouldBeOfType<NotFoundResult>();
    }

    [Theory, AutoData]
    public async Task Update_IdMismatch_ReturnBadRequest(Guid id, Customer customer)
    {
        // Act
        var response = await _customersController.Update(id, customer);

        // Assert
        response.Result.ShouldBeOfType<BadRequestResult>();
        _customerServiceMock.Verify(
            s => s.UpdateAsync(It.IsAny<Guid>(), It.IsAny<Customer>()),
            Times.Never
        );
    }

    #endregion

    #region Export

    [Fact]
    public async Task Export_CustomersExist_ReturnCsvFile()
    {
        // Arrange
        _customerServiceMock.Setup(s => s.ExportToCsvAsync()).ReturnsAsync("Id;LastName");

        // Act
        var response = await _customersController.Export();

        // Assert
        var fileResult = response.ShouldBeOfType<FileContentResult>();
        fileResult.ContentType.ShouldBe("text/csv");
        fileResult.FileDownloadName.ShouldBe("customers.csv");
        fileResult.FileContents.Take(3).ShouldBe(Encoding.UTF8.GetPreamble());
    }

    #endregion
}
