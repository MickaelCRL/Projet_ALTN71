using System.Text;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using RepairIT.SalesService.Controllers;
using RepairIT.SalesService.Services;
using RepairIT.Shared.Results;
using RepairIT.Shared.Sales;
using Shouldly;

namespace RepairIT.SalesService.Tests;

public class SalesControllerTests
{
    private readonly Mock<ISaleService> _saleServiceMock;
    private readonly SalesController _salesController;

    public SalesControllerTests()
    {
        _saleServiceMock = new Mock<ISaleService>();
        _salesController = new SalesController(
            _saleServiceMock.Object,
            NullLogger<SalesController>.Instance
        );
    }

    #region GetAll

    [Theory, AutoSaleData]
    public async Task GetAll_SalesExist_ReturnOk(List<Sale> sales)
    {
        // Arrange
        _saleServiceMock
            .Setup(s => s.GetAllAsync())
            .ReturnsAsync(Result.Success<IEnumerable<Sale>>(sales));

        // Act
        var response = await _salesController.GetAll();

        // Assert
        var okResult = response.Result.ShouldBeOfType<OkObjectResult>();
        okResult.Value.ShouldBe(sales);
    }

    #endregion

    #region GetById

    [Theory, AutoSaleData]
    public async Task GetById_SaleExist_ReturnOk(Sale sale)
    {
        // Arrange
        _saleServiceMock.Setup(s => s.GetByIdAsync(sale.Id)).ReturnsAsync(sale);

        // Act
        var response = await _salesController.GetById(sale.Id);

        // Assert
        var okResult = response.Result.ShouldBeOfType<OkObjectResult>();
        okResult.Value.ShouldBe(sale);
    }

    [Theory, AutoSaleData]
    public async Task GetById_SaleNotExist_ReturnNotFound(Guid id)
    {
        // Arrange
        _saleServiceMock
            .Setup(s => s.GetByIdAsync(id))
            .ReturnsAsync(SaleErrors.CouldNotFindSaleById);

        // Act
        var response = await _salesController.GetById(id);

        // Assert
        response.Result.ShouldBeOfType<NotFoundResult>();
    }

    #endregion

    #region Add

    [Theory, AutoSaleData]
    public async Task Add_NewSale_ReturnCreated(Sale sale)
    {
        // Arrange
        _saleServiceMock.Setup(s => s.AddAsync(sale)).ReturnsAsync(sale);

        // Act
        var response = await _salesController.Add(sale);

        // Assert
        var createdResult = response.Result.ShouldBeOfType<CreatedAtActionResult>();
        createdResult.ActionName.ShouldBe(nameof(SalesController.GetById));
        createdResult.Value.ShouldBe(sale);
    }

    #endregion

    #region Statistics and dashboard

    [Theory, AutoSaleData]
    public async Task GetStatistics_ReturnOk(SalesStatistics statistics)
    {
        // Arrange
        _saleServiceMock.Setup(s => s.GetStatisticsAsync()).ReturnsAsync(statistics);

        // Act
        var response = await _salesController.GetStatistics();

        // Assert
        var okResult = response.Result.ShouldBeOfType<OkObjectResult>();
        okResult.Value.ShouldBe(statistics);
    }

    [Theory, AutoSaleData]
    public async Task GetMonthlyRevenues_ReturnOk(List<MonthlyRevenue> monthlyRevenues)
    {
        // Arrange
        _saleServiceMock
            .Setup(s => s.GetMonthlyRevenuesAsync())
            .ReturnsAsync(Result.Success<IEnumerable<MonthlyRevenue>>(monthlyRevenues));

        // Act
        var response = await _salesController.GetMonthlyRevenues();

        // Assert
        var okResult = response.Result.ShouldBeOfType<OkObjectResult>();
        okResult.Value.ShouldBe(monthlyRevenues);
    }

    [Theory, AutoSaleData]
    public async Task GetTopProducts_ReturnOk(List<TopProduct> topProducts)
    {
        // Arrange
        _saleServiceMock
            .Setup(s => s.GetTopProductsAsync(3))
            .ReturnsAsync(Result.Success<IEnumerable<TopProduct>>(topProducts));

        // Act
        var response = await _salesController.GetTopProducts(3);

        // Assert
        var okResult = response.Result.ShouldBeOfType<OkObjectResult>();
        okResult.Value.ShouldBe(topProducts);
    }

    [Theory, AutoSaleData]
    public async Task GetDashboard_ReturnOk(SalesDashboard dashboard)
    {
        // Arrange
        _saleServiceMock.Setup(s => s.GetDashboardAsync()).ReturnsAsync(dashboard);

        // Act
        var response = await _salesController.GetDashboard();

        // Assert
        var okResult = response.Result.ShouldBeOfType<OkObjectResult>();
        okResult.Value.ShouldBe(dashboard);
    }

    #endregion

    #region Exports

    [Fact]
    public async Task ExportMonthlyRevenues_ReturnCsvFile()
    {
        // Arrange
        _saleServiceMock
            .Setup(s => s.ExportMonthlyRevenuesToCsvAsync())
            .ReturnsAsync("Year;Month;SalesCount;Revenue");

        // Act
        var response = await _salesController.ExportMonthlyRevenues();

        // Assert
        var fileResult = response.ShouldBeOfType<FileContentResult>();
        fileResult.ContentType.ShouldBe("text/csv");
        fileResult.FileDownloadName.ShouldBe("revenue.csv");
        fileResult.FileContents.Take(3).ShouldBe(Encoding.UTF8.GetPreamble());
    }

    [Fact]
    public async Task ExportTopProducts_ReturnCsvFile()
    {
        // Arrange
        _saleServiceMock
            .Setup(s => s.ExportTopProductsToCsvAsync(5))
            .ReturnsAsync("ComputerId;SalesCount;Revenue");

        // Act
        var response = await _salesController.ExportTopProducts(5);

        // Assert
        var fileResult = response.ShouldBeOfType<FileContentResult>();
        fileResult.ContentType.ShouldBe("text/csv");
        fileResult.FileDownloadName.ShouldBe("top-products.csv");
    }

    #endregion
}
