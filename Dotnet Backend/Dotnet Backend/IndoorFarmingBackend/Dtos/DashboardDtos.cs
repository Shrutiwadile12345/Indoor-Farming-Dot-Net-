namespace IndoorFarmingBackend.Dtos
{
    public record DashboardStatsDto(
        double TotalSales,
        int TotalOrders,
        int TotalProducts,
        int TotalUsers,
        int ActiveCropsCount,
        int TotalProductsCount
    );

    public record SalesDataDto(
        string Date,
        double TotalAmount
    );
}
