using CRNProductManagement.Domain.Entities;

namespace CRNProductManagement.Application.Interfaces.Repositories;

public interface IProductRepository : IGenericRepository<Product>
{
    Task<(IEnumerable<Product>, int)> GetPagedAsync(
    int pageNumber,
    int pageSize,
    string? search,
    string? sortBy,
    string? createdBy);
}