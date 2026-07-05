using CRNProductManagement.Application.Interfaces.Repositories;
using CRNProductManagement.Domain.Entities;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;

namespace CRNProductManagement.Infrastructure.Data.Repositories;

public class ProductRepository
    : GenericRepository<Product>, IProductRepository
{
    public ProductRepository(ApplicationDbContext context)
        : base(context)
    {
    }

    public async Task<(IEnumerable<Product>, int)> GetPagedAsync(
    int pageNumber,
    int pageSize,
    string? search,
    string? sortBy,
    string? createdBy)
    {
        IQueryable<Product> query =
            _context.Products
                .Include(x => x.Items)
                .AsNoTracking();

        if (!string.IsNullOrWhiteSpace(search))
        {
            query = query.Where(x =>
                x.ProductName.Contains(search));
        }

        if (!string.IsNullOrWhiteSpace(createdBy))
        {
            query = query.Where(x =>
                x.CreatedBy.Contains(createdBy));
        }

        query = sortBy?.ToLower() switch
        {
            "productname" => query.OrderBy(x => x.ProductName),
            "createdon" => query.OrderByDescending(x => x.CreatedOn),
            _ => query.OrderBy(x => x.Id)
        };

        int totalRecords =
            await query.CountAsync();

        var products =
            await query
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

        return (products, totalRecords);
    }
}