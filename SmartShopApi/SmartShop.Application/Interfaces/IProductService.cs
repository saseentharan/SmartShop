using SmartShop.Application.DTOs.Product;

namespace SmartShop.Application.Interfaces
{
    public interface IProductService
    {
        Task<PagedResultDto<ProductResponseDto>> GetAllAsync(ProductQueryDto query);
        Task<ProductResponseDto?> GetByIdAsync(int id);
        Task<ProductResponseDto> CreateAsync(CreateProductDto dto, int sellerId);
        Task<ProductResponseDto?> UpdateAsync(int id, UpdateProductDto dto, int requestingUserId, string requestingUserRole);
        Task<bool> DeleteAsync(int id, int requestingUserId, string requestingUserRole);
    }
}
