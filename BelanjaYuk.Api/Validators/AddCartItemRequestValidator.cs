using BelanjaYuk.Shared.DTOs.Cart;
using FluentValidation;

namespace BelanjaYuk.Api.Validators;

public class AddCartItemRequestValidator : AbstractValidator<AddCartItemRequest>
{
    public AddCartItemRequestValidator()
    {
        RuleFor(x => x.ProductId)
            .NotEmpty().WithMessage("Produk wajib dipilih.");

        RuleFor(x => x.Quantity)
            .GreaterThan(0).WithMessage("Jumlah harus lebih dari 0.")
            .LessThanOrEqualTo(99).WithMessage("Jumlah maksimal 99.");
    }
}

