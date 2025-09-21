using eCommerce.BusinessLogicLayer.DTO;
using FluentValidation;

namespace eCommerce.BusinessLogicLayer.Validators;

public class ProductUpdateRequestValidator:AbstractValidator<ProductUpdateRequest>
{
    public ProductUpdateRequestValidator()
    {
        RuleFor(temp=>temp.ProductId).NotEmpty().WithMessage("Product Id is required");
        RuleFor(temp=>temp.ProductName).NotEmpty().WithMessage("Product Name is required");
        RuleFor(temp=>temp.Category).IsInEnum().WithMessage("Category must be valid");
        RuleFor(temp=>temp.UnitPrice).InclusiveBetween(0,double.MaxValue).WithMessage($"Unit Price should be between 0 to {double.MaxValue}");
        RuleFor(temp=>temp.QuantityInStock).InclusiveBetween(0,int.MaxValue).WithMessage($"QuantityInStock Price should be between 0 to {int.MaxValue}");
    }
}