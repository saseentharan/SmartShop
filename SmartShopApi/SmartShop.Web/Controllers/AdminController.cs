using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SmartShop.Application.DTOs.Admin;
using SmartShop.Application.Interfaces;

namespace SmartShop.Web.Controllers
{
    [Authorize(Roles = "Admin")]
    [ApiController]
    [Route("api/[controller]")]
    public class AdminController : ControllerBase
    {
        private readonly IAdminService _admin;
        private readonly IOrderService _orders;

        public AdminController(IAdminService admin, IOrderService orders)
        {
            _admin = admin;
            _orders = orders;
        }

        [HttpGet("orders")]
        public async Task<IActionResult> GetAllOrders()
            => Ok(await _orders.GetAllOrdersAsync());

        [HttpGet("dashboard")]
        public async Task<IActionResult> GetDashboard()
            => Ok(await _admin.GetDashboardMetricsAsync());

        [HttpGet("dashboard/revenue-by-date")]
        public async Task<IActionResult> GetRevenueByDate([FromQuery] DateTime startDate, [FromQuery] DateTime endDate)
            => Ok(await _admin.GetRevenueByDateAsync(startDate, endDate));

        [HttpGet("dashboard/top-products")]
        public async Task<IActionResult> GetTopProducts([FromQuery] int count = 10)
            => Ok(await _admin.GetTopProductsAsync(count));

        [HttpGet("users")]
        public async Task<IActionResult> GetAllUsers()
            => Ok(await _admin.GetAllUsersAsync());

        [HttpPut("users/{userId}/role")]
        public async Task<IActionResult> UpdateUserRole(int userId, [FromBody] UpdateUserRoleDto dto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            var (success, message) = await _admin.UpdateUserRoleAsync(userId, dto);
            if (!success) return NotFound(new { message });

            return Ok(new { message });
        }
    }
}
