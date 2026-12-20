using RepairIT.Shared.Results;
using RepairIT.Shared.Sales;

namespace RepairIT.SalesService.Services;

public interface ISaleService
{
    Task<Result<IEnumerable<Sale>>> GetAllAsync();
    Task<Result<Sale>> GetByIdAsync(Guid id);
    Task<Result<Sale>> AddAsync(Sale sale);
    Task<Result<SalesStatistics>> GetStatisticsAsync();
    Task<Result<IEnumerable<MonthlyRevenue>>> GetMonthlyRevenuesAsync();
    Task<Result<IEnumerable<TopProduct>>> GetTopProductsAsync(int count);
    Task<Result<SalesDashboard>> GetDashboardAsync();
    Task<Result<string>> ExportMonthlyRevenuesToCsvAsync();
    Task<Result<string>> ExportTopProductsToCsvAsync(int count);
}
