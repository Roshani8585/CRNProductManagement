using AutoMapper;
using FluentAssertions;
using Microsoft.Extensions.Logging;
using Moq;
using Xunit;
using CRNProductManagement.Application.DTOs.Product;
using CRNProductManagement.Application.Interfaces;
using CRNProductManagement.Application.Interfaces.Repositories;
using CRNProductManagement.Application.Services;
using CRNProductManagement.Domain.Entities;
using CRNProductManagement.Domain.Exceptions;

namespace CRNProductManagement.Application.Tests.Services;

public class ProductServiceTests
{
    private readonly Mock<IUnitOfWork> _unitOfWorkMock;
    private readonly Mock<IProductRepository> _productRepositoryMock;
    private readonly Mock<IMapper> _mapperMock;
    private readonly Mock<ILogger<ProductService>> _loggerMock;

public ProductServiceTests()
    {
        _unitOfWorkMock = new Mock<IUnitOfWork>();
        _productRepositoryMock = new Mock<IProductRepository>();
        _mapperMock = new Mock<IMapper>();
        _loggerMock = new Mock<ILogger<ProductService>>();

        _unitOfWorkMock
            .Setup(x => x.Products)
            .Returns(_productRepositoryMock.Object);
    }

    [Fact]
    public async Task GetByIdAsync_ShouldReturnProduct_WhenProductExists()
    {
        // Arrange
        var product = new Product
        {
            Id = 1,
            ProductName = "Electronic"
        };

        var response = new ProductResponse
        {
            Id = 1,
            ProductName = "Electronic"
        };

        _productRepositoryMock
            .Setup(x => x.GetByIdAsync(1))
            .ReturnsAsync(product);

        _mapperMock
            .Setup(x => x.Map<ProductResponse>(product))
            .Returns(response);

        var service = new ProductService(
            _unitOfWorkMock.Object,
            _mapperMock.Object,
            _loggerMock.Object);

        // Act
        var result = await service.GetByIdAsync(1);

        // Assert
        result.Should().NotBeNull();
        result!.Id.Should().Be(1);
        result.ProductName.Should().Be("Electronic");
    }

    [Fact]
    public async Task GetByIdAsync_ShouldThrowNotFoundException_WhenProductDoesNotExist()
    {
        // Arrange
        _productRepositoryMock
            .Setup(x => x.GetByIdAsync(1))
            .ReturnsAsync((Product?)null);

        var service = new ProductService(
            _unitOfWorkMock.Object,
            _mapperMock.Object,
            _loggerMock.Object);

        // Act
        Func<Task> action = async () =>
            await service.GetByIdAsync(1);

        // Assert
        await action.Should()
            .ThrowAsync<NotFoundException>();
    }

    [Fact]
    public async Task CreateAsync_ShouldCreateProduct()
    {
        // Arrange
        var request = new CreateProductRequest
        {
            ProductName = "Laptop"
        };

        var service = new ProductService(
            _unitOfWorkMock.Object,
            _mapperMock.Object,
            _loggerMock.Object);

        // Act
        await service.CreateAsync(request);

        // Assert
        _productRepositoryMock.Verify(
            x => x.AddAsync(It.IsAny<Product>()),
            Times.Once);

        _unitOfWorkMock.Verify(
            x => x.SaveChangesAsync(),
            Times.Once);
    }

    [Fact]
    public async Task DeleteAsync_ShouldDeleteProduct()
    {
        // Arrange
        var product = new Product
        {
            Id = 1,
            ProductName = "Electronic"
        };

        _productRepositoryMock
            .Setup(x => x.GetByIdAsync(1))
            .ReturnsAsync(product);

        var service = new ProductService(
            _unitOfWorkMock.Object,
            _mapperMock.Object,
            _loggerMock.Object);

        // Act
        await service.DeleteAsync(1);

        // Assert
        _productRepositoryMock.Verify(
            x => x.Delete(product),
            Times.Once);

        _unitOfWorkMock.Verify(
            x => x.SaveChangesAsync(),
            Times.Once);
    }

    [Fact]
    public async Task UpdateAsync_ShouldUpdateProduct()
    {
        // Arrange
        var product = new Product
        {
            Id = 1,
            ProductName = "Old Product"
        };


var request = new UpdateProductRequest
{
    ProductName = "New Product"
};

        _productRepositoryMock
            .Setup(x => x.GetByIdAsync(1))
            .ReturnsAsync(product);

        var service = new ProductService(
            _unitOfWorkMock.Object,
            _mapperMock.Object,
            _loggerMock.Object);

        // Act
        await service.UpdateAsync(1, request);

        // Assert
        product.ProductName.Should().Be("New Product");

        _productRepositoryMock.Verify(
            x => x.Update(product),
            Times.Once);

        _unitOfWorkMock.Verify(
            x => x.SaveChangesAsync(),
            Times.Once);


}
    [Fact]
    public async Task GetAllAsync_ShouldReturnAllProducts()
    {
// Arrange


var products = new List<Product>
{
    new()
    {
        Id = 1,
        ProductName = "Laptop"
    },
    new()
    {
        Id = 2,
        ProductName = "Mobile"
    }
};

        var responses = new List<ProductResponse>
{
    new()
    {
        Id = 1,
        ProductName = "Laptop"
    },
    new()
    {
        Id = 2,
        ProductName = "Mobile"
    }
};

        _productRepositoryMock
            .Setup(x => x.GetAllAsync())
            .ReturnsAsync(products);

        _mapperMock
            .Setup(x =>
                x.Map<IEnumerable<ProductResponse>>(products))
            .Returns(responses);

        var service = new ProductService(
            _unitOfWorkMock.Object,
            _mapperMock.Object,
            _loggerMock.Object);

        // Act

        var result = await service.GetAllAsync();

        // Assert

        result.Should().HaveCount(2);


}
    [Fact]
    public async Task GetPagedAsync_ShouldReturnPagedProducts()
    {
// Arrange


var parameters = new ProductQueryParameters
{
    PageNumber = 1,
    PageSize = 10
};

        var products = new List<Product>
{
    new()
    {
        Id = 1,
        ProductName = "Laptop"
    }
};

        var responses = new List<ProductResponse>
{
    new()
    {
        Id = 1,
        ProductName = "Laptop"
    }
};

        _productRepositoryMock
            .Setup(x =>
                x.GetPagedAsync(
                    parameters.PageNumber,
                    parameters.PageSize,
                    parameters.Search,
                    parameters.SortBy,
                    parameters.CreatedBy))
            .ReturnsAsync((products, 1));

        _mapperMock
            .Setup(x =>
                x.Map<IEnumerable<ProductResponse>>(products))
            .Returns(responses);

        var service = new ProductService(
            _unitOfWorkMock.Object,
            _mapperMock.Object,
            _loggerMock.Object);

        // Act

        var result = await service.GetPagedAsync(parameters);

        // Assert

        result.Should().NotBeNull();

        result.TotalRecords.Should().Be(1);

        result.Items.Should().HaveCount(1);


}

}
