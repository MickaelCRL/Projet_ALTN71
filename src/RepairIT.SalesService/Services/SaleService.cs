using System.Globalization;
using System.Text;
using Microsoft.EntityFrameworkCore;
using RepairIT.Shared.Results;
using RepairIT.Shared.Sales;

namespace RepairIT.SalesService.Services;

public class SaleService(SaleContext context) : ISaleService
{
    private const int DashboardTopProductsCount = 5;
    private const int DashboardLatestSalesCount = 10;

    public async Task<Result<IEnumerable<Sale>>> GetAllAsync()
    {
        var sales = await context.Sales.OrderByDescending(s => s.SaleDate).ToListAsync();
        return Result.Success<IEnumerable<Sale>>(sales);
    }

    public async Task<Result<Sale>> GetByIdAsync(Guid id)
    {
        var sale = await context.Sales.FirstOrDefaultAsync(s => s.Id == id);
        if (sale == null)
        {
            return SaleErrors.CouldNotFindSaleById;
        }

        return sale;
    }

    public async Task<Result<Sale>> AddAsync(Sale sale)
    {
        context.Sales.Add(sale);
        await context.SaveChangesAsync();

        return sale;
    }

    public async Task<Result<SalesStatistics>> GetStatisticsAsync()
    {
        var salesCount = await context.Sales.CountAsync();
        var totalRevenue = await context.Sales.SumAsync(s => s.Amount);
        var averageSaleAmount = salesCount == 0 ? 0 : Math.Round(totalRevenue / salesCount, 2);

        return new SalesStatistics(salesCount, totalRevenue, averageSaleAmount);
    }

    public async Task<Result<IEnumerable<MonthlyRevenue>>> GetMonthlyRevenuesAsync()
    {
        var monthlyRevenues = await context
            .Sales.GroupBy(s => new { s.SaleDate.Year, s.SaleDate.Month })
            .OrderBy(g => g.Key.Year)
            .ThenBy(g => g.Key.Month)
            .Select(g => new MonthlyRevenue(
                g.Key.Year,
                g.Key.Month,
                g.Count(),
                g.Sum(s => s.Amount)
            ))
            .ToListAsync();

        return Result.Success<IEnumerable<MonthlyRevenue>>(monthlyRevenues);
    }

    public async Task<Result<IEnumerable<TopProduct>>> GetTopProductsAsync(int count)
    {
        var topProducts = await context
            .Sales.GroupBy(s => s.ComputerId)
            .OrderByDescending(g => g.Count())
            .ThenByDescending(g => g.Sum(s => s.Amount))
            .Take(count)
            .Select(g => new TopProduct(g.Key, g.Count(), g.Sum(s => s.Amount)))
            .ToListAsync();

        return Result.Success<IEnumerable<TopProduct>>(topProducts);
    }

    public async Task<Result<SalesDashboard>> GetDashboardAsync()
    {
        var statistics = await GetStatisticsAsync();
        var monthlyRevenues = await GetMonthlyRevenuesAsync();
        var topProducts = await GetTopProductsAsync(DashboardTopProductsCount);
        var latestSales = await context
            .Sales.OrderByDescending(s => s.SaleDate)
            .Take(DashboardLatestSalesCount)
            .ToListAsync();

        return new SalesDashboard(
            statistics.Value,
            monthlyRevenues.Value,
            topProducts.Value,
            latestSales
        );
    }

    public async Task<Result<string>> ExportMonthlyRevenuesToCsvAsync()
    {
        var monthlyRevenues = await GetMonthlyRevenuesAsync();

        var csv = new StringBuilder().AppendLine("Year;Month;SalesCount;Revenue");
        foreach (var revenue in monthlyRevenues.Value)
        {
            csv.AppendLine(
                string.Join(
                    ';',
                    revenue.Year,
                    revenue.Month,
                    revenue.SalesCount,
                    revenue.Revenue.ToString(CultureInfo.InvariantCulture)
                )
            );
        }

        return csv.ToString();
    }

    public async Task<Result<string>> ExportTopProductsToCsvAsync(int count)
    {
        var topProducts = await GetTopProductsAsync(count);

        var csv = new StringBuilder().AppendLine("ComputerId;SalesCount;Revenue");
        foreach (var product in topProducts.Value)
        {
            csv.AppendLine(
                string.Join(
                    ';',
                    product.ComputerId,
                    product.SalesCount,
                    product.Revenue.ToString(CultureInfo.InvariantCulture)
                )
            );
        }

        return csv.ToString();
    }
}
