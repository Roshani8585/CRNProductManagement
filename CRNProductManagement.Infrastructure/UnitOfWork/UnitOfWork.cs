using CRNProductManagement.Application.Interfaces;
using CRNProductManagement.Application.Interfaces.Repositories;
using CRNProductManagement.Infrastructure.Data.Repositories;

namespace CRNProductManagement.Infrastructure.Data.UnitOfWork;

public class UnitOfWork : IUnitOfWork
{
    private readonly ApplicationDbContext _context;

    public IProductRepository Products { get; }
    //public IItemRepository Items { get; }
    public UnitOfWork(
        ApplicationDbContext context,
        IProductRepository productRepository)
    {
        _context = context;
        Products = productRepository;
        //Items = new ItemRepository(context);
    }

    public async Task<int> SaveChangesAsync()
    {
        return await _context.SaveChangesAsync();
    }
}