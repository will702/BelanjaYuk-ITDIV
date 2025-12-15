using BelanjaYuk.Shared.DTOs.Sellers;
using FluentValidation;

namespace BelanjaYuk.Api.Validators;

public class UpdateSellerRequestValidator : AbstractValidator<UpdateSellerRequest>
{
    public UpdateSellerRequestValidator()
    {
        RuleFor(x => x.SellerName)
            .NotEmpty().WithMessage("Nama toko wajib diisi.")
            .MinimumLength(3).WithMessage("Nama toko minimal 3 karakter.")
            .MaximumLength(40).WithMessage("Nama toko maksimal 40 karakter.");

        RuleFor(x => x.PhoneNumber)
            .Must(phone => string.IsNullOrEmpty(phone) || IsValidPhoneNumber(phone))
            .WithMessage("Nomor HP harus diawali dengan 08 atau +628 dan memiliki 10-13 digit.")
            .When(x => !string.IsNullOrEmpty(x.PhoneNumber));

        RuleFor(x => x.Description)
            .NotEmpty().WithMessage("Deskripsi wajib diisi.")
            .MinimumLength(30).WithMessage("Deskripsi minimal 30 karakter.")
            .MaximumLength(2000).WithMessage("Deskripsi maksimal 2000 karakter.");

        RuleFor(x => x.Address)
            .NotEmpty().WithMessage("Alamat wajib diisi.")
            .MinimumLength(10).WithMessage("Alamat minimal 10 karakter.");
    }

    private bool IsValidPhoneNumber(string phone)
    {
        var cleaned = phone.Replace(" ", "").Replace("-", "");
        
        if (cleaned.StartsWith("08"))
        {
            var digits = cleaned.Substring(2);
            return digits.Length >= 8 && digits.Length <= 11 && digits.All(char.IsDigit);
        }
        else if (cleaned.StartsWith("+628"))
        {
            var digits = cleaned.Substring(4);
            return digits.Length >= 8 && digits.Length <= 11 && digits.All(char.IsDigit);
        }

        return false;
    }
}

