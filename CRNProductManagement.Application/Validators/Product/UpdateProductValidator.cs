using CRNProductManagement.Application.DTOs.Product;
using FluentValidation;

namespace CRNProductManagement.Application.Validators.Product;

public class UpdateProductValidator : AbstractValidator<UpdateProductRequest>
{
    public UpdateProductValidator()
    {
        RuleFor(x => x.ProductName)
            .NotEmpty()
            .MaximumLength(255);
    }
}