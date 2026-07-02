using CRNProductManagement.Application.DTOs.Product;
using FluentValidation;

namespace CRNProductManagement.Application.Validators.Product;

public class CreateProductValidator : AbstractValidator<CreateProductRequest>
{
    public CreateProductValidator()
    {
        RuleFor(x => x.ProductName)
            .NotEmpty()
            .MaximumLength(255);
    }
}