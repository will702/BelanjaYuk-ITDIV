using BelanjaYuk.Shared.DTOs.Products;
using FluentValidation;

namespace BelanjaYuk.Api.Validators;

public class UpdateProductRequestValidator : AbstractValidator<UpdateProductRequest>
{
    public UpdateProductRequestValidator()
    {
        RuleFor(x => x.ProductName)
            .NotEmpty().WithMessage("Nama produk wajib diisi.")
            .MinimumLength(3).WithMessage("Nama produk minimal 3 karakter.")
            .MaximumLength(200).WithMessage("Nama produk maksimal 200 karakter.");

        RuleFor(x => x.IdCategory)
            .NotEmpty().WithMessage("Kategori wajib diisi.");

        RuleFor(x => x.Price)
            .GreaterThan(0).WithMessage("Harga harus lebih besar dari 0.");

        RuleFor(x => x.DiscountPercent)
            .GreaterThanOrEqualTo(0).WithMessage("Persentase diskon tidak boleh negatif.")
            .LessThanOrEqualTo(100).WithMessage("Persentase diskon tidak boleh lebih dari 100%.")
            .When(x => x.DiscountPercent.HasValue);

        RuleFor(x => x.DiscountAmount)
            .GreaterThanOrEqualTo(0).WithMessage("Jumlah diskon tidak boleh negatif.")
            .LessThanOrEqualTo(x => x.Price).WithMessage("Jumlah diskon tidak boleh lebih besar dari harga.")
            .When(x => x.DiscountAmount.HasValue);

        RuleFor(x => x.Stock)
            .GreaterThanOrEqualTo(0).WithMessage("Stok tidak boleh negatif.");
    }
}

