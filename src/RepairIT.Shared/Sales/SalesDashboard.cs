namespace RepairIT.Shared.Sales;

public record SalesDashboard(
    SalesStatistics Statistics,
    IEnumerable<MonthlyRevenue> MonthlyRevenues,
    IEnumerable<TopProduct> TopProducts,
    IEnumerable<Sale> LatestSales
);
