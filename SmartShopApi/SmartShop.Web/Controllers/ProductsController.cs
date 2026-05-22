using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SmartShop.Application.DTOs.Product;
using SmartShop.Application.Interfaces;

namespace SmartShop.Web.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProductsController : ControllerBase
    {
        private readonly IProductService _products;

        public ProductsController(IProductService products) => _products = products;

        [HttpGet]
        public async Task<IActionResult> GetAll([FromQuery] ProductQueryDto query)
            => Ok(await _products.GetAllAsync(query));

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var product = await _products.GetByIdAsync(id);
            return product == null ? NotFound() : Ok(product);
        }

        [Authorize(Roles = "Admin,Seller")]
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateProductDto dto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            var sellerId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            var product = await _products.CreateAsync(dto, sellerId);
            return StatusCode(201, product);
        }

        [Authorize(Roles = "Admin,Seller")]
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] UpdateProductDto dto)
        {
            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            var userRole = User.FindFirstValue(ClaimTypes.Role) ?? string.Empty;
            var product = await _products.UpdateAsync(id, dto, userId, userRole);
            return product == null ? NotFound(new { message = "Product not found or access denied." }) : Ok(product);
        }

        [Authorize(Roles = "Admin,Seller")]
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            var userRole = User.FindFirstValue(ClaimTypes.Role) ?? string.Empty;
            var deleted = await _products.DeleteAsync(id, userId, userRole);
            return deleted ? NoContent() : NotFound(new { message = "Product not found or access denied." });
        }
    }
}
