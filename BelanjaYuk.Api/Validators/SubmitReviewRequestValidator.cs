using BelanjaYuk.Shared.DTOs.Orders;
using FluentValidation;

namespace BelanjaYuk.Api.Validators;

public class SubmitReviewRequestValidator : AbstractValidator<SubmitReviewRequest>
{
    public SubmitReviewRequestValidator()
    {
        RuleFor(x => x.IdTransactionDetail)
            .NotEmpty().WithMessage("Detail transaksi wajib dipilih.");

        RuleFor(x => x.Rating)
            .InclusiveBetween(1, 5).WithMessage("Rating harus antara 1-5.");

        RuleFor(x => x.Comment)
            .MinimumLength(5).WithMessage("Komentar minimal 5 karakter.")
            .MaximumLength(1000).WithMessage("Komentar maksimal 1000 karakter.")
            .When(x => !string.IsNullOrEmpty(x.Comment));
    }
}

