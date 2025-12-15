using BelanjaYuk.Shared.DTOs.Cart;
using FluentValidation;

namespace BelanjaYuk.Api.Validators;

public class CheckoutRequestValidator : AbstractValidator<CheckoutRequest>
{
    public CheckoutRequestValidator()
    {
        RuleFor(x => x.PaymentId)
            .NotEmpty().WithMessage("Metode pembayaran wajib dipilih.");

        RuleFor(x => x.ShippingCost)
            .GreaterThanOrEqualTo(0).WithMessage("Biaya pengiriman tidak boleh negatif.");
    }
}

