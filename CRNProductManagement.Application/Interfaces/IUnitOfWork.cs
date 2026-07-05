using CRNProductManagement.Application.Interfaces.Repositories;

namespace CRNProductManagement.Application.Interfaces;

public interface IUnitOfWork
{
    IProductRepository Products { get; }

    Task<int> SaveChangesAsync();
    //IItemRepository Items { get; }
}