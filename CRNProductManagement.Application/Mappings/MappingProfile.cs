using AutoMapper;
using CRNProductManagement.Application.DTOs.Item;
using CRNProductManagement.Application.DTOs.Product;
using CRNProductManagement.Domain.Entities;

namespace CRNProductManagement.Application.Mappings;

public class MappingProfile : Profile
{
    public MappingProfile()
    {
        CreateMap<Product, ProductResponse>();

        CreateMap<CreateProductRequest, Product>();

        CreateMap<UpdateProductRequest, Product>();
        CreateMap<Item, ItemResponse>();

        CreateMap<Product, ProductResponse>();
    }
}