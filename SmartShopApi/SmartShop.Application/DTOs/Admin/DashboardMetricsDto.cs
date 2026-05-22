namespace SmartShop.Application.DTOs.Admin
{
    public class DashboardMetricsDto
    {
        public int TotalOrders { get; set; }
        public decimal TotalRevenue { get; set; }
        public int TotalProducts { get; set; }
        public int TotalUsers { get; set; }
    }
}
