using Microsoft.EntityFrameworkCore;
using SmartShop.Application.DTOs.Order;
using SmartShop.Application.Interfaces;
using SmartShop.Domain.Entities.Orders;
using SmartShop.Domain.Enums;
using SmartShop.Persistence;

namespace SmartShop.Application.Services
{
    public class OrderService : IOrderService
    {
        private readonly ApplicationDbContext _db;

        public OrderService(ApplicationDbContext db) => _db = db;

        public async Task<(bool Success, OrderResponseDto? Order, string Message)> CreateOrderAsync(int userId, CreateOrderDto dto)
        {
            var cart = await _db.Carts
                .Include(c => c.Items)
                    .ThenInclude(i => i.Product)
                .FirstOrDefaultAsync(c => c.UserId == userId);

            if (cart == null || !cart.Items.Any())
                return (false, null, "Cart is empty.");

            foreach (var item in cart.Items)
            {
                if (item.Product == null || item.Product.StockQuantity < item.Quantity)
                    return (false, null, $"Insufficient stock for product '{item.Product?.Name}'.");
            }

            var order = new Order
            {
                OrderNumber = $"ORD-{DateTime.UtcNow:yyyyMMddHHmmss}-{userId}",
                UserId = userId,
                OrderDate = DateTime.UtcNow,
                TotalAmount = cart.Items.Sum(i => i.Quantity * i.UnitPrice),
                Status = OrderStatus.Pending,
                ShippingAddress = dto.ShippingAddress,
                BillingAddress = dto.BillingAddress,
                Items = cart.Items.Select(i => new OrderItem
                {
                    ProductId = i.ProductId,
                    Quantity = i.Quantity,
                    UnitPrice = i.UnitPrice
                }).ToList()
            };

            foreach (var item in cart.Items)
                item.Product!.StockQuantity -= item.Quantity;

            _db.Orders.Add(order);
            _db.CartItems.RemoveRange(cart.Items);
            await _db.SaveChangesAsync();

            return (true, await MapOrderAsync(order.Id), "Order placed successfully.");
        }

        public async Task<List<OrderResponseDto>> GetUserOrdersAsync(int userId)
        {
            var ids = await _db.Orders.Where(o => o.UserId == userId).Select(o => o.Id).ToListAsync();
            var result = new List<OrderResponseDto>();
            foreach (var id in ids)
            {
                var dto = await MapOrderAsync(id);
                if (dto != null) result.Add(dto);
            }
            return result;
        }

        public async Task<OrderResponseDto?> GetOrderByIdAsync(int orderId, int userId, string userRole)
        {
            var order = await _db.Orders.FindAsync(orderId);
            if (order == null) return null;
            if (userRole != "Admin" && order.UserId != userId) return null;
            return await MapOrderAsync(orderId);
        }

        public async Task<(bool Success, string Message)> UpdateStatusAsync(int orderId, UpdateOrderStatusDto dto)
        {
            var order = await _db.Orders.FindAsync(orderId);
            if (order == null) return (false, "Order not found.");

            if (dto.Status == OrderStatus.Cancelled && order.Status == OrderStatus.Shipped)
                return (false, "Cannot cancel an order that has already shipped.");

            order.Status = dto.Status;
            if (dto.Status == OrderStatus.Shipped) order.ShippedDate = DateTime.UtcNow;
            if (dto.Status == OrderStatus.Delivered) order.DeliveredDate = DateTime.UtcNow;

            await _db.SaveChangesAsync();
            return (true, "Status updated.");
        }

        public async Task<List<OrderResponseDto>> GetAllOrdersAsync()
        {
            var ids = await _db.Orders.OrderByDescending(o => o.OrderDate).Select(o => o.Id).ToListAsync();
            var result = new List<OrderResponseDto>();
            foreach (var id in ids)
            {
                var dto = await MapOrderAsync(id);
                if (dto != null) result.Add(dto);
            }
            return result;
        }

        private async Task<OrderResponseDto?> MapOrderAsync(int orderId)
        {
            var o = await _db.Orders
                .Include(o => o.Items)
                    .ThenInclude(i => i.Product)
                .FirstOrDefaultAsync(o => o.Id == orderId);

            if (o == null) return null;

            return new OrderResponseDto
            {
                Id = o.Id,
                OrderNumber = o.OrderNumber,
                OrderDate = o.OrderDate,
                TotalAmount = o.TotalAmount,
                Status = o.Status,
                ShippingAddress = o.ShippingAddress,
                BillingAddress = o.BillingAddress,
                ShippedDate = o.ShippedDate,
                DeliveredDate = o.DeliveredDate,
                Items = o.Items.Select(i => new OrderItemResponseDto
                {
                    Id = i.Id,
                    ProductId = i.ProductId,
                    ProductName = i.Product?.Name ?? string.Empty,
                    Quantity = i.Quantity,
                    UnitPrice = i.UnitPrice,
                    LineTotal = i.LineTotal
                }).ToList()
            };
        }
    }
}
