using Microsoft.EntityFrameworkCore;
using SmartShop.Application.DTOs.Cart;
using SmartShop.Application.Interfaces;
using SmartShop.Domain.Entities.Cart;
using SmartShop.Persistence;

namespace SmartShop.Application.Services
{
    public class CartService : ICartService
    {
        private readonly ApplicationDbContext _db;

        public CartService(ApplicationDbContext db) => _db = db;

        public async Task<CartResponseDto> GetCartAsync(int userId)
        {
            var cart = await GetOrCreateCartAsync(userId);
            return MapToDto(cart);
        }

        public async Task<CartResponseDto> AddItemAsync(int userId, AddCartItemDto dto)
        {
            var product = await _db.Products.FindAsync(dto.ProductId)
                ?? throw new InvalidOperationException("Product not found.");

            if (product.StockQuantity < dto.Quantity)
                throw new InvalidOperationException("Insufficient stock.");

            var cart = await GetOrCreateCartAsync(userId);

            var existing = cart.Items.FirstOrDefault(i => i.ProductId == dto.ProductId);
            if (existing != null)
            {
                existing.Quantity += dto.Quantity;
            }
            else
            {
                cart.Items.Add(new CartItem
                {
                    CartId = cart.Id,
                    ProductId = dto.ProductId,
                    Quantity = dto.Quantity,
                    UnitPrice = product.Price
                });
            }

            cart.LastModifiedDate = DateTime.UtcNow;
            await _db.SaveChangesAsync();

            return MapToDto(cart);
        }

        public async Task<CartResponseDto> UpdateItemAsync(int userId, int cartItemId, UpdateCartItemDto dto)
        {
            var cart = await GetOrCreateCartAsync(userId);
            var item = cart.Items.FirstOrDefault(i => i.Id == cartItemId)
                ?? throw new InvalidOperationException("Cart item not found.");

            var product = await _db.Products.FindAsync(item.ProductId);
            if (product != null && product.StockQuantity < dto.Quantity)
                throw new InvalidOperationException("Insufficient stock.");

            item.Quantity = dto.Quantity;
            cart.LastModifiedDate = DateTime.UtcNow;
            await _db.SaveChangesAsync();

            return MapToDto(cart);
        }

        public async Task<CartResponseDto> RemoveItemAsync(int userId, int cartItemId)
        {
            var cart = await GetOrCreateCartAsync(userId);
            var item = cart.Items.FirstOrDefault(i => i.Id == cartItemId)
                ?? throw new InvalidOperationException("Cart item not found.");

            _db.CartItems.Remove(item);
            cart.LastModifiedDate = DateTime.UtcNow;
            await _db.SaveChangesAsync();

            return MapToDto(cart);
        }

        public async Task ClearCartAsync(int userId)
        {
            var cart = await GetOrCreateCartAsync(userId);
            _db.CartItems.RemoveRange(cart.Items);
            cart.LastModifiedDate = DateTime.UtcNow;
            await _db.SaveChangesAsync();
        }

        private async Task<Cart> GetOrCreateCartAsync(int userId)
        {
            var cart = await _db.Carts
                .Include(c => c.Items)
                    .ThenInclude(i => i.Product)
                .FirstOrDefaultAsync(c => c.UserId == userId);

            if (cart == null)
            {
                cart = new Cart { UserId = userId, CreatedDate = DateTime.UtcNow, LastModifiedDate = DateTime.UtcNow };
                _db.Carts.Add(cart);
                await _db.SaveChangesAsync();
            }

            return cart;
        }

        private static CartResponseDto MapToDto(Cart cart) => new()
        {
            CartId = cart.Id,
            Items = cart.Items.Select(i => new CartItemResponseDto
            {
                Id = i.Id,
                ProductId = i.ProductId,
                ProductName = i.Product?.Name ?? string.Empty,
                ProductImageUrl = i.Product?.ImageUrl ?? string.Empty,
                Quantity = i.Quantity,
                UnitPrice = i.UnitPrice
            }).ToList()
        };
    }
}
