using Microsoft.EntityFrameworkCore;
using SmartShop.Application.DTOs.Admin;
using SmartShop.Application.Interfaces;
using SmartShop.Domain.Entities.Auth;
using SmartShop.Persistence;

namespace SmartShop.Application.Services
{
    public class AdminService : IAdminService
    {
        private readonly ApplicationDbContext _db;

        public AdminService(ApplicationDbContext db) => _db = db;

        public async Task<DashboardMetricsDto> GetDashboardMetricsAsync() => new()
        {
            TotalOrders = await _db.Orders.CountAsync(),
            TotalRevenue = await _db.Orders.SumAsync(o => (decimal?)o.TotalAmount) ?? 0,
            TotalProducts = await _db.Products.CountAsync(),
            TotalUsers = await _db.Users.CountAsync()
        };

        public async Task<List<RevenueByDateDto>> GetRevenueByDateAsync(DateTime startDate, DateTime endDate)
        {
            return await _db.Orders
                .Where(o => o.OrderDate >= startDate && o.OrderDate <= endDate)
                .GroupBy(o => o.OrderDate.Date)
                .Select(g => new RevenueByDateDto
                {
                    Date = g.Key,
                    Revenue = g.Sum(o => o.TotalAmount),
                    OrderCount = g.Count()
                })
                .OrderBy(r => r.Date)
                .ToListAsync();
        }

        public async Task<List<TopProductDto>> GetTopProductsAsync(int count = 10)
        {
            return await _db.OrderItems
                .Include(i => i.Product)
                .GroupBy(i => new { i.ProductId, i.Product.Name })
                .Select(g => new TopProductDto
                {
                    ProductId = g.Key.ProductId,
                    ProductName = g.Key.Name,
                    TotalQuantitySold = g.Sum(i => i.Quantity),
                    TotalRevenue = g.Sum(i => i.Quantity * i.UnitPrice)
                })
                .OrderByDescending(p => p.TotalQuantitySold)
                .Take(count)
                .ToListAsync();
        }

        public async Task<List<UserSummaryDto>> GetAllUsersAsync()
        {
            return await _db.Users
                .Include(u => u.UserRoles)
                .Select(u => new UserSummaryDto
                {
                    Id = u.Id,
                    Username = u.Username,
                    Email = u.Email,
                    FullName = u.FullName,
                    IsActive = u.IsActive,
                    CreatedAt = u.CreatedAt,
                    Roles = u.UserRoles.Select(r => r.Role).ToList()
                })
                .ToListAsync();
        }

        public async Task<UserSummaryDto?> GetUserByIdAsync(int userId)
        {
            var u = await _db.Users.Include(u => u.UserRoles).FirstOrDefaultAsync(u => u.Id == userId);
            if (u == null) return null;
            return new UserSummaryDto
            {
                Id = u.Id,
                Username = u.Username,
                Email = u.Email,
                FullName = u.FullName,
                IsActive = u.IsActive,
                CreatedAt = u.CreatedAt,
                Roles = u.UserRoles.Select(r => r.Role).ToList()
            };
        }

        public async Task<(bool Success, string Message)> UpdateUserRoleAsync(int userId, UpdateUserRoleDto dto)
        {
            var user = await _db.Users.Include(u => u.UserRoles).FirstOrDefaultAsync(u => u.Id == userId);
            if (user == null) return (false, "User not found.");

            _db.UserRoles.RemoveRange(user.UserRoles);
            _db.UserRoles.Add(new UserRole
            {
                UserId = userId,
                Role = dto.Role,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            });
            await _db.SaveChangesAsync();

            return (true, $"Role updated to {dto.Role}.");
        }
    }
}
