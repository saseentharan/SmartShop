using SmartShop.Domain.Enums;

namespace SmartShop.Application.DTOs.Order
{
    public class UpdateOrderStatusDto
    {
        public OrderStatus Status { get; set; }
    }
}
