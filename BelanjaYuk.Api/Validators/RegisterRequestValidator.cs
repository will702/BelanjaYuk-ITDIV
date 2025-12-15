using BelanjaYuk.Shared.DTOs.Auth;
using FluentValidation;

namespace BelanjaYuk.Api.Validators;

public class RegisterRequestValidator : AbstractValidator<RegisterRequest>
{
    public RegisterRequestValidator()
    {
        RuleFor(x => x.FullName)
            .NotEmpty().WithMessage("Nama lengkap wajib diisi.")
            .MinimumLength(3).WithMessage("Nama lengkap minimal 3 karakter.");

        RuleFor(x => x.Username)
            .NotEmpty().WithMessage("Username wajib diisi.")
            .MinimumLength(5).WithMessage("Username minimal 5 karakter.")
            .MaximumLength(30).WithMessage("Username maksimal 30 karakter.")
            .Matches(@"^[a-z0-9_]+$").WithMessage("Username hanya boleh mengandung huruf kecil, angka, dan underscore.")
            .Must(username => !username.StartsWith('_') && !username.EndsWith('_'))
                .WithMessage("Username tidak boleh diawali atau diakhiri dengan underscore.");

        RuleFor(x => x.Email)
            .NotEmpty().WithMessage("Email wajib diisi.")
            .EmailAddress().WithMessage("Format email tidak valid.");

        RuleFor(x => x.PhoneNumber)
            .Must(phone => string.IsNullOrEmpty(phone) || IsValidPhoneNumber(phone))
            .WithMessage("Nomor HP harus diawali dengan 08 atau +628 dan memiliki 10-13 digit.");

        RuleFor(x => x.Password)
            .NotEmpty().WithMessage("Password wajib diisi.")
            .MinimumLength(8).WithMessage("Password minimal 8 karakter.")
            .Must(BeValidPassword).WithMessage("Password harus mengandung huruf besar, huruf kecil, dan angka.");

        RuleFor(x => x.ConfirmPassword)
            .Equal(x => x.Password).WithMessage("Konfirmasi password tidak sama dengan password.");

        RuleFor(x => x.DateOfBirth)
            .Must(dob => !dob.HasValue || IsAtLeast13YearsOld(dob!.Value))
            .WithMessage("Tanggal lahir harus memenuhi minimal usia 13 tahun.");

        RuleFor(x => x.IdGender)
            .NotEmpty().WithMessage("Jenis kelamin wajib diisi.");

        // Address validation (optional but if provided, must meet criteria)
        When(x => !string.IsNullOrWhiteSpace(x.AddressLine1), () =>
        {
            RuleFor(x => x.AddressLine1)
                .MinimumLength(10).WithMessage("Alamat minimal 10 karakter.");

            RuleFor(x => x.Province)
                .NotEmpty().WithMessage("Provinsi wajib diisi jika alamat diisi.");

            RuleFor(x => x.City)
                .NotEmpty().WithMessage("Kota wajib diisi jika alamat diisi.");

            RuleFor(x => x.Subdistrict)
                .NotEmpty().WithMessage("Kecamatan wajib diisi jika alamat diisi.");

            RuleFor(x => x.PostalCode)
                .NotEmpty().WithMessage("Kode pos wajib diisi jika alamat diisi.")
                .Matches(@"^\d{5}$").WithMessage("Kode pos harus 5 digit.");
        });
    }

    private bool IsValidPhoneNumber(string phone)
    {
        // Remove spaces and hyphens
        var cleaned = phone.Replace(" ", "").Replace("-", "");
        
        // Check if starts with 08 or +628
        if (cleaned.StartsWith("08"))
        {
            // Remove 08 prefix, check remaining digits
            var digits = cleaned.Substring(2);
            return digits.Length >= 8 && digits.Length <= 11 && digits.All(char.IsDigit);
        }
        else if (cleaned.StartsWith("+628"))
        {
            // Remove +628 prefix, check remaining digits
            var digits = cleaned.Substring(4);
            return digits.Length >= 8 && digits.Length <= 11 && digits.All(char.IsDigit);
        }

        return false;
    }

    private bool BeValidPassword(string password)
    {
        return password.Any(char.IsUpper) &&
               password.Any(char.IsLower) &&
               password.Any(char.IsDigit);
    }

    private bool IsAtLeast13YearsOld(DateTime dateOfBirth)
    {
        var today = DateTime.Today;
        var age = today.Year - dateOfBirth.Year;
        if (dateOfBirth.Date > today.AddYears(-age)) age--;
        return age >= 13;
    }
}

