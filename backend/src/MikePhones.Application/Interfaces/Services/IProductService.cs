using MikePhones.Application.Common;
using MikePhones.Application.DTOs.Products;

namespace MikePhones.Application.Interfaces.Services;

public interface IProductService
{
    Task<PagedResult<ProductDto>> SearchAsync(ProductFilterRequest filter, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<ProductDto>> GetFeaturedAsync(int count, CancellationToken cancellationToken = default);
    Task<ProductDto?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<ProductDto> CreateAsync(UpsertProductRequest request, CancellationToken cancellationToken = default);
    Task<bool> UpdateAsync(int id, UpsertProductRequest request, CancellationToken cancellationToken = default);
    Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default);
    Task<bool> AddRatingAsync(int id, AddProductRatingRequest request, CancellationToken cancellationToken = default);
}
