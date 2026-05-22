using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SmartShop.Application.DTOs.Order;
using SmartShop.Application.Interfaces;

namespace SmartShop.Web.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class OrdersController : ControllerBase
    {
        private readonly IOrderService _orders;

        public OrdersController(IOrderService orders) => _orders = orders;

        private int UserId => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        private string UserRole => User.FindFirstValue(ClaimTypes.Role) ?? string.Empty;

        [HttpPost]
        public async Task<IActionResult> CreateOrder([FromBody] CreateOrderDto dto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            var (success, order, message) = await _orders.CreateOrderAsync(UserId, dto);
            if (!success) return BadRequest(new { message });

            return StatusCode(201, order);
        }

        [HttpGet]
        public async Task<IActionResult> GetMyOrders()
            => Ok(await _orders.GetUserOrdersAsync(UserId));

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var order = await _orders.GetOrderByIdAsync(id, UserId, UserRole);
            return order == null ? NotFound() : Ok(order);
        }

        [Authorize(Roles = "Admin")]
        [HttpPut("{id}/status")]
        public async Task<IActionResult> UpdateStatus(int id, [FromBody] UpdateOrderStatusDto dto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            var (success, message) = await _orders.UpdateStatusAsync(id, dto);
            if (!success) return BadRequest(new { message });

            return Ok(new { message });
        }
    }
}
