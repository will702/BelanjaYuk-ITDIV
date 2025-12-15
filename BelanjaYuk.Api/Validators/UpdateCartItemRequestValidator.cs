using BelanjaYuk.Shared.DTOs.Cart;
using FluentValidation;

namespace BelanjaYuk.Api.Validators;

public class UpdateCartItemRequestValidator : AbstractValidator<UpdateCartItemRequest>
{
    public UpdateCartItemRequestValidator()
    {
        RuleFor(x => x.Quantity)
            .GreaterThanOrEqualTo(1).WithMessage("Jumlah minimal 1.")
            .LessThanOrEqualTo(99).WithMessage("Jumlah maksimal 99.");
    }
}

