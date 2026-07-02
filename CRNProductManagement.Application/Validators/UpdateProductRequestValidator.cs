using CRNProductManagement.Application.DTOs.Product;
using FluentValidation;

namespace CRNProductManagement.Application.Validators;

public class UpdateProductRequestValidator
    : AbstractValidator<UpdateProductRequest>
{
    public UpdateProductRequestValidator()
    {
        RuleFor(x => x.ProductName)
            .NotEmpty()
            .WithMessage("Product Name is required.")
            .MaximumLength(100);
    }
}