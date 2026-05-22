using SmartShop.Application.DTOs.Order;

namespace SmartShop.Application.Interfaces
{
    public interface IOrderService
    {
        Task<(bool Success, OrderResponseDto? Order, string Message)> CreateOrderAsync(int userId, CreateOrderDto dto);
        Task<List<OrderResponseDto>> GetUserOrdersAsync(int userId);
        Task<OrderResponseDto?> GetOrderByIdAsync(int orderId, int userId, string userRole);
        Task<(bool Success, string Message)> UpdateStatusAsync(int orderId, UpdateOrderStatusDto dto);
        Task<List<OrderResponseDto>> GetAllOrdersAsync();
    }
}
