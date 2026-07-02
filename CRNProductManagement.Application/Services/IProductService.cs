using CRNProductManagement.Application.DTOs.Common;
using CRNProductManagement.Application.DTOs.Product;

namespace CRNProductManagement.Application.Interfaces.Services;

public interface IProductService
{
    Task<IEnumerable<ProductResponse>> GetAllAsync();

    Task<ProductResponse?> GetByIdAsync(int id);

    Task<int> CreateAsync(CreateProductRequest request);

    Task UpdateAsync(int id, UpdateProductRequest request);

    Task DeleteAsync(int id);
    Task<PagedResponse<ProductResponse>> GetPagedAsync(
    ProductQueryParameters parameters);
}