using AutoMapper;
using CRNProductManagement.Application.DTOs.Common;
using CRNProductManagement.Application.DTOs.Product;
using CRNProductManagement.Application.Interfaces;
using CRNProductManagement.Application.Interfaces.Services;
using CRNProductManagement.Domain.Entities;
using CRNProductManagement.Domain.Exceptions;
using Microsoft.Extensions.Logging;

namespace CRNProductManagement.Application.Services;

public class ProductService : IProductService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    private readonly ILogger<ProductService> _logger;

    public ProductService(
        IUnitOfWork unitOfWork,
        IMapper mapper,
        ILogger<ProductService> logger)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
        _logger = logger;
    }

    public async Task<IEnumerable<ProductResponse>> GetAllAsync()
    {
        var products = await _unitOfWork.Products.GetAllAsync();

        return _mapper.Map<IEnumerable<ProductResponse>>(products);
    }

    public async Task<ProductResponse?> GetByIdAsync(int id)
    {
        var product = await _unitOfWork.Products.GetByIdAsync(id);

        if (product is null)
            throw new NotFoundException($"Product with Id {id} not found.");

        return _mapper.Map<ProductResponse>(product);
    }

    public async Task<int> CreateAsync(
      CreateProductRequest request)
    {
        var product = new Product
        {
            ProductName = request.ProductName,
            CreatedBy = "Admin",
            CreatedOn = DateTime.UtcNow
        };

        foreach (var item in request.Items)
        {
            product.Items.Add(new Item
            {
                Quantity = item.Quantity
            });
        }
        try
        {
            await _unitOfWork.Products
                .AddAsync(product);

            await _unitOfWork.SaveChangesAsync();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error occurred while creating product.");
            throw;
        }
        return product.Id;
    }
    public async Task UpdateAsync(int id, UpdateProductRequest request)
    {
        var product = await _unitOfWork.Products.GetByIdAsync(id);

        if (product is null)
            throw new NotFoundException($"Product with Id {id} not found.");
        _logger.LogInformation("Updating product Id : {Id}", id);
        product.ProductName = request.ProductName;
        product.ModifiedBy = "Admin";
        product.ModifiedOn = DateTime.UtcNow;

        _unitOfWork.Products.Update(product);

        await _unitOfWork.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id)
    {
        var product = await _unitOfWork.Products.GetByIdAsync(id);
        _logger.LogWarning("Deleting product Id : {Id}", id);
        if (product is null)
            throw new NotFoundException($"Product with Id {id} not found.");

        _unitOfWork.Products.Delete(product);

        await _unitOfWork.SaveChangesAsync();
    }
    public async Task<PagedResponse<ProductResponse>> GetPagedAsync(
       ProductQueryParameters parameters)
    {
        var (products, totalRecords) =
            await _unitOfWork.Products.GetPagedAsync(
                parameters.PageNumber,
                parameters.PageSize,
                parameters.Search,
                parameters.SortBy,
                parameters.CreatedBy);

        return new PagedResponse<ProductResponse>
        {
            Items = _mapper.Map<IEnumerable<ProductResponse>>(products),
            PageNumber = parameters.PageNumber,
            PageSize = parameters.PageSize,
            TotalRecords = totalRecords,
            TotalPages = (int)Math.Ceiling(
                totalRecords / (double)parameters.PageSize)
        };
    }
}