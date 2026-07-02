using Asp.Versioning;
using CRNProductManagement.Application.Common.Constants;
using CRNProductManagement.Application.DTOs.Common;
using CRNProductManagement.Application.DTOs.Product;
using CRNProductManagement.Application.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CRNProductManagement.API.Controllers;
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/[controller]")]
public class ProductController : ControllerBase
{
    private readonly IProductService _productService;

    public ProductController(IProductService productService)
    {
        _productService = productService;
    }


    /// <summary>
    /// Get all products with pagination.
    /// </summary>
    /// <param name="parameters"></param>
    /// <returns>List of products</returns>
    [Authorize]
    [HttpGet]
    public async Task<IActionResult> GetAll(
    [FromQuery] ProductQueryParameters parameters)
    {
        try
        {
            var products = await _productService.GetPagedAsync(parameters);

            return Ok(products);
        }
        catch (Exception ex)
        {
            return Ok(ex.ToString());
        }
    }
    /// <summary>
    /// Get product by id.
    /// </summary>
    /// <param name="id"></param>
    /// <returns>Single product</returns>
    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var product = await _productService.GetByIdAsync(id);

        return Ok(new ApiResponse<ProductResponse>
        {
            Success = true,
            Message = "Product fetched successfully",
            Data = product
        });
    }
    /// <summary>
    /// Create a new product.
    /// </summary>
    /// <param name="request"></param>
    /// <returns>Created product id</returns>
    [Authorize(Roles = RoleConstants.Admin)]
    [HttpPost]
    public async Task<IActionResult> Create(CreateProductRequest request)
    {
        var id = await _productService.CreateAsync(request);

        return Ok(new ApiResponse<int>
        {
            Success = true,
            Message = "Product created successfully",
            Data = id
        });
    }
    /// <summary>
    /// Update existing product.
    /// </summary>
    [Authorize(Roles = RoleConstants.Admin)]
    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, UpdateProductRequest request)
    {
        await _productService.UpdateAsync(id, request);

        return Ok(new ApiResponse<object>
        {
            Success = true,

            Message = "Product updated successfully"
        });
    }

    /// <summary>
    /// Delete product by id.
    /// </summary>
    [Authorize(Roles = RoleConstants.Admin)]
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        await _productService.DeleteAsync(id);

        return Ok(new ApiResponse<object>
        {
            Success = true,
            Message = "Product deleted successfully"
        });
    }
}