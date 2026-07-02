using CRNProductManagement.Application.DTOs.Product;
using FluentValidation;

namespace CRNProductManagement.Application.Validators;

public class CreateProductRequestValidator
    : AbstractValidator<CreateProductRequest>
{
    public CreateProductRequestValidator()
    {
        RuleFor(x => x.ProductName)
            .NotEmpty()
            .WithMessage("Product Name is required.")
            .MaximumLength(100)
            .WithMessage("Maximum length is 100.");
    }
}