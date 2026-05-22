using Microsoft.EntityFrameworkCore;
using SmartShop.Application.DTOs.Product;
using SmartShop.Application.Interfaces;
using SmartShop.Domain.Entities.Products;
using SmartShop.Persistence;

namespace SmartShop.Application.Services
{
    public class ProductService : IProductService
    {
        private readonly ApplicationDbContext _db;

        public ProductService(ApplicationDbContext db) => _db = db;

        public async Task<PagedResultDto<ProductResponseDto>> GetAllAsync(ProductQueryDto query)
        {
            var q = _db.Products.Include(p => p.Category).Include(p => p.Seller).AsQueryable();

            if (!string.IsNullOrWhiteSpace(query.SearchTerm))
                q = q.Where(p => p.Name.Contains(query.SearchTerm) || p.Description.Contains(query.SearchTerm));

            if (query.CategoryId.HasValue) q = q.Where(p => p.CategoryId == query.CategoryId.Value);
            if (query.MinPrice.HasValue) q = q.Where(p => p.Price >= query.MinPrice.Value);
            if (query.MaxPrice.HasValue) q = q.Where(p => p.Price <= query.MaxPrice.Value);

            q = query.SortBy switch
            {
                "price_asc"  => q.OrderBy(p => p.Price),
                "price_desc" => q.OrderByDescending(p => p.Price),
                "rating"     => q.OrderByDescending(p => p.Rating),
                _            => q.OrderByDescending(p => p.CreatedDate)
            };

            var total = await q.CountAsync();
            var items = await q
                .Skip((query.PageNumber - 1) * query.PageSize)
                .Take(query.PageSize)
                .Select(p => MapToDto(p))
                .ToListAsync();

            return new PagedResultDto<ProductResponseDto>
            {
                Items = items,
                TotalCount = total,
                PageNumber = query.PageNumber,
                PageSize = query.PageSize
            };
        }

        public async Task<ProductResponseDto?> GetByIdAsync(int id)
        {
            var p = await _db.Products.Include(p => p.Category).Include(p => p.Seller).FirstOrDefaultAsync(p => p.Id == id);
            return p == null ? null : MapToDto(p);
        }

        public async Task<ProductResponseDto> CreateAsync(CreateProductDto dto, int sellerId)
        {
            var product = new Product
            {
                Name = dto.Name,
                Description = dto.Description,
                Price = dto.Price,
                CategoryId = dto.CategoryId,
                SellerId = sellerId,
                ImageUrl = dto.ImageUrl,
                StockQuantity = dto.StockQuantity,
                CreatedDate = DateTime.UtcNow,
                UpdatedDate = DateTime.UtcNow
            };
            _db.Products.Add(product);
            await _db.SaveChangesAsync();

            return (await GetByIdAsync(product.Id))!;
        }

        public async Task<ProductResponseDto?> UpdateAsync(int id, UpdateProductDto dto, int requestingUserId, string requestingUserRole)
        {
            var product = await _db.Products.FindAsync(id);
            if (product == null) return null;

            if (requestingUserRole != "Admin" && product.SellerId != requestingUserId) return null;

            if (dto.Name != null) product.Name = dto.Name;
            if (dto.Description != null) product.Description = dto.Description;
            if (dto.Price.HasValue) product.Price = dto.Price.Value;
            if (dto.CategoryId.HasValue) product.CategoryId = dto.CategoryId.Value;
            if (dto.ImageUrl != null) product.ImageUrl = dto.ImageUrl;
            if (dto.StockQuantity.HasValue) product.StockQuantity = dto.StockQuantity.Value;
            product.UpdatedDate = DateTime.UtcNow;

            await _db.SaveChangesAsync();
            return await GetByIdAsync(id);
        }

        public async Task<bool> DeleteAsync(int id, int requestingUserId, string requestingUserRole)
        {
            var product = await _db.Products.FindAsync(id);
            if (product == null) return false;

            if (requestingUserRole != "Admin" && product.SellerId != requestingUserId) return false;

            _db.Products.Remove(product);
            await _db.SaveChangesAsync();
            return true;
        }

        private static ProductResponseDto MapToDto(Product p) => new()
        {
            Id = p.Id,
            Name = p.Name,
            Description = p.Description,
            Price = p.Price,
            CategoryId = p.CategoryId,
            CategoryName = p.Category?.Name ?? string.Empty,
            SellerId = p.SellerId,
            SellerName = p.Seller?.Username ?? string.Empty,
            ImageUrl = p.ImageUrl,
            StockQuantity = p.StockQuantity,
            Rating = p.Rating,
            ReviewCount = p.ReviewCount,
            CreatedDate = p.CreatedDate,
            UpdatedDate = p.UpdatedDate
        };
    }
}
