using Microsoft.EntityFrameworkCore;
using Moq;
using Moq.EntityFrameworkCore;
using RepairIT.Shared.Sales;
using Shouldly;

namespace RepairIT.SalesService.Tests;

public class SaleServiceTests
{
    private static readonly Guid Laptop = Guid.NewGuid();
    private static readonly Guid Desktop = Guid.NewGuid();
    private static readonly Guid Server = Guid.NewGuid();

    private readonly Mock<SaleContext> _saleContextMock;
    private readonly Services.SaleService _saleService;

    public SaleServiceTests()
    {
        _saleContextMock = new Mock<SaleContext>(new DbContextOptions<SaleContext>());
        _saleService = new Services.SaleService(_saleContextMock.Object);
    }

    private static List<Sale> KnownSales() =>
        [
            new()
            {
                SaleDate = new DateOnly(2026, 10, 3),
                Amount = 1000m,
                ComputerId = Laptop,
            },
            new()
            {
                SaleDate = new DateOnly(2026, 10, 20),
                Amount = 500m,
                ComputerId = Desktop,
            },
            new()
            {
                SaleDate = new DateOnly(2026, 11, 8),
                Amount = 1000m,
                ComputerId = Laptop,
            },
            new()
            {
                SaleDate = new DateOnly(2026, 12, 1),
                Amount = 2000m,
                ComputerId = Server,
            },
        ];

    #region GetAll

    [Theory, AutoSaleData]
    public async Task GetAllAsync_SalesExist_ReturnSalesFromNewestToOldest(List<Sale> sales)
    {
        // Arrange
        _saleContextMock.Setup(c => c.Sales).ReturnsDbSet(sales);

        // Act
        var result = await _saleService.GetAllAsync();

        // Assert
        result.IsSuccess.ShouldBeTrue();
        result.Value.ShouldBe(sales.OrderByDescending(s => s.SaleDate));
    }

    #endregion

    #region GetById

    [Theory, AutoSaleData]
    public async Task GetByIdAsync_SaleExist_ReturnSale(Sale sale)
    {
        // Arrange
        _saleContextMock.Setup(c => c.Sales).ReturnsDbSet([sale]);

        // Act
        var result = await _saleService.GetByIdAsync(sale.Id);

        // Assert
        result.IsSuccess.ShouldBeTrue();
        result.Value.ShouldBe(sale);
    }

    [Theory, AutoSaleData]
    public async Task GetByIdAsync_SaleNotExist_ReturnFailure(Guid id)
    {
        // Arrange
        _saleContextMock.Setup(c => c.Sales).ReturnsDbSet([]);

        // Act
        var result = await _saleService.GetByIdAsync(id);

        // Assert
        result.IsSuccess.ShouldBeFalse();
        result.Error.ShouldBe(SaleErrors.CouldNotFindSaleById);
    }

    #endregion

    #region Add

    [Theory, AutoSaleData]
    public async Task AddAsync_ValidSale_RegisterSale(Sale sale)
    {
        // Arrange
        _saleContextMock.Setup(c => c.Sales.Add(It.IsAny<Sale>()));

        // Act
        var result = await _saleService.AddAsync(sale);

        // Assert
        _saleContextMock.Verify(c => c.Sales.Add(sale), Times.Once);
        _saleContextMock.Verify(c => c.SaveChangesAsync(default), Times.Once);

        result.IsSuccess.ShouldBeTrue();
        result.Value.ShouldBe(sale);
    }

    #endregion

    #region GetStatistics

    [Fact]
    public async Task GetStatisticsAsync_SalesExist_ReturnCountRevenueAndAverage()
    {
        // Arrange
        _saleContextMock.Setup(c => c.Sales).ReturnsDbSet(KnownSales());

        // Act
        var result = await _saleService.GetStatisticsAsync();

        // Assert
        result.IsSuccess.ShouldBeTrue();
        result.Value.ShouldBe(new SalesStatistics(4, 4500m, 1125m));
    }

    [Fact]
    public async Task GetStatisticsAsync_NoSales_ReturnZeros()
    {
        // Arrange
        _saleContextMock.Setup(c => c.Sales).ReturnsDbSet([]);

        // Act
        var result = await _saleService.GetStatisticsAsync();

        // Assert
        result.IsSuccess.ShouldBeTrue();
        result.Value.ShouldBe(new SalesStatistics(0, 0m, 0m));
    }

    #endregion

    #region GetMonthlyRevenues

    [Fact]
    public async Task GetMonthlyRevenuesAsync_SalesExist_ReturnRevenuePerMonthInOrder()
    {
        // Arrange
        _saleContextMock.Setup(c => c.Sales).ReturnsDbSet(KnownSales());

        // Act
        var result = await _saleService.GetMonthlyRevenuesAsync();

        // Assert
        result.IsSuccess.ShouldBeTrue();
        result.Value.ShouldBe(
            [
                new MonthlyRevenue(2026, 10, 2, 1500m),
                new MonthlyRevenue(2026, 11, 1, 1000m),
                new MonthlyRevenue(2026, 12, 1, 2000m),
            ]
        );
    }

    #endregion

    #region GetTopProducts

    [Fact]
    public async Task GetTopProductsAsync_SalesExist_ReturnMostSoldComputersFirst()
    {
        // Arrange
        _saleContextMock.Setup(c => c.Sales).ReturnsDbSet(KnownSales());

        // Act
        var result = await _saleService.GetTopProductsAsync(2);

        // Assert
        result.IsSuccess.ShouldBeTrue();
        result.Value.ShouldBe([new TopProduct(Laptop, 2, 2000m), new TopProduct(Server, 1, 2000m)]);
    }

    #endregion

    #region GetDashboard

    [Fact]
    public async Task GetDashboardAsync_SalesExist_ReturnAllIndicators()
    {
        // Arrange
        var sales = KnownSales();
        _saleContextMock.Setup(c => c.Sales).ReturnsDbSet(sales);

        // Act
        var result = await _saleService.GetDashboardAsync();

        // Assert
        result.IsSuccess.ShouldBeTrue();
        result.Value.Statistics.SalesCount.ShouldBe(4);
        result.Value.MonthlyRevenues.Count().ShouldBe(3);
        result.Value.TopProducts.First().ComputerId.ShouldBe(Laptop);
        result.Value.LatestSales.First().ShouldBe(sales.MaxBy(s => s.SaleDate));
    }

    #endregion

    #region Exports

    [Fact]
    public async Task ExportMonthlyRevenuesToCsvAsync_SalesExist_ReturnOneLinePerMonth()
    {
        // Arrange
        _saleContextMock.Setup(c => c.Sales).ReturnsDbSet(KnownSales());

        // Act
        var result = await _saleService.ExportMonthlyRevenuesToCsvAsync();

        // Assert
        result.IsSuccess.ShouldBeTrue();

        var lines = result.Value.Split(Environment.NewLine, StringSplitOptions.RemoveEmptyEntries);
        lines.ShouldBe(
            ["Year;Month;SalesCount;Revenue", "2026;10;2;1500", "2026;11;1;1000", "2026;12;1;2000"]
        );
    }

    [Fact]
    public async Task ExportTopProductsToCsvAsync_SalesExist_ReturnOneLinePerProduct()
    {
        // Arrange
        _saleContextMock.Setup(c => c.Sales).ReturnsDbSet(KnownSales());

        // Act
        var result = await _saleService.ExportTopProductsToCsvAsync(1);

        // Assert
        result.IsSuccess.ShouldBeTrue();

        var lines = result.Value.Split(Environment.NewLine, StringSplitOptions.RemoveEmptyEntries);
        lines.ShouldBe(["ComputerId;SalesCount;Revenue", $"{Laptop};2;2000"]);
    }

    #endregion
}
