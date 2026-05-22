using SmartShop.Application.DTOs.Admin;
using SmartShop.Application.DTOs.Order;

namespace SmartShop.Application.Interfaces
{
    public interface IAdminService
    {
        Task<DashboardMetricsDto> GetDashboardMetricsAsync();
        Task<List<RevenueByDateDto>> GetRevenueByDateAsync(DateTime startDate, DateTime endDate);
        Task<List<TopProductDto>> GetTopProductsAsync(int count = 10);
        Task<List<UserSummaryDto>> GetAllUsersAsync();
        Task<UserSummaryDto?> GetUserByIdAsync(int userId);
        Task<(bool Success, string Message)> UpdateUserRoleAsync(int userId, UpdateUserRoleDto dto);
    }
}
