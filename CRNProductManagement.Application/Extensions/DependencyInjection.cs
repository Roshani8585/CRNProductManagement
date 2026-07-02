using CRNProductManagement.Application.Interfaces.Services;
using CRNProductManagement.Application.Mappings;
using CRNProductManagement.Application.Services;
using CRNProductManagement.Application.Validators;
using FluentValidation;
using FluentValidation.AspNetCore;
using Microsoft.Extensions.DependencyInjection;
using System.Reflection;
namespace CRNProductManagement.Application.Extensions;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddAutoMapper(Assembly.GetExecutingAssembly());

        services.AddValidatorsFromAssembly(Assembly.GetExecutingAssembly());

        services.AddScoped<IProductService, ProductService>();
        services.AddScoped<IAuthService, AuthService>();
        services.AddAutoMapper(typeof(MappingProfile));

        services.AddValidatorsFromAssembly(
            typeof(DependencyInjection).Assembly);
        
services.AddValidatorsFromAssemblyContaining<CreateProductRequestValidator>();

        services.AddFluentValidationAutoValidation();
        return services;
    }
}