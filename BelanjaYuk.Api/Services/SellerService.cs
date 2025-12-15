using BelanjaYuk.Api.Data;
using BelanjaYuk.Api.Models;
using BelanjaYuk.Shared.DTOs.Sellers;
using Microsoft.EntityFrameworkCore;
using System.Text.RegularExpressions;

namespace BelanjaYuk.Api.Services;

public class SellerService : ISellerService
{
    private readonly BelanjaYukDbContext _context;
    private readonly ILogger<SellerService> _logger;

    public SellerService(BelanjaYukDbContext context, ILogger<SellerService> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task<(SellerDto? seller, string? errorMessage)> CreateSellerAsync(Guid userId, CreateSellerRequest request)
    {
        // Check if user already has a seller profile
        var existingSeller = await _context.UserSellers.FirstOrDefaultAsync(s => s.IdUser == userId);
        if (existingSeller != null)
        {
            return (null, "Anda sudah memiliki profil seller.");
        }

        // Generate seller code (unique identifier)
        var sellerCode = GenerateSellerCode();
        
        // Generate URL slug from seller name
        var sellerUrl = GenerateSellerUrl(request.SellerName);
        
        // Check URL uniqueness
        var urlExists = await _context.UserSellers.AnyAsync(s => s.SellerUrl == sellerUrl);
        if (urlExists)
        {
            // Append random suffix if URL exists
            sellerUrl = $"{sellerUrl}-{Guid.NewGuid().ToString().Substring(0, 8)}";
        }

        var seller = new MsUserSeller
        {
            IdUserSeller = Guid.NewGuid(),
            IdUser = userId,
            SellerCode = sellerCode,
            SellerName = request.SellerName,
            SellerUrl = sellerUrl,
            Description = request.Description,
            PhoneNumber = request.PhoneNumber,
            Address = request.Address,
            IsActive = true,
            CreatedAt = DateTime.UtcNow
        };

        _context.UserSellers.Add(seller);
        
        try
        {
            await _context.SaveChangesAsync();
            
            return (MapToDto(seller), null);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating seller");
            return (null, "Terjadi kesalahan saat membuat profil seller.");
        }
    }

    public async Task<SellerDto?> GetSellerByIdAsync(Guid sellerId)
    {
        var seller = await _context.UserSellers
            .FirstOrDefaultAsync(s => s.IdUserSeller == sellerId);

        if (seller == null) return null;

        return MapToDto(seller);
    }

    public async Task<SellerDto?> GetSellerByUserIdAsync(Guid userId)
    {
        var seller = await _context.UserSellers
            .FirstOrDefaultAsync(s => s.IdUser == userId);

        if (seller == null) return null;

        return MapToDto(seller);
    }

    public async Task<SellerDto?> UpdateSellerAsync(Guid sellerId, Guid userId, UpdateSellerRequest request)
    {
        var seller = await _context.UserSellers
            .FirstOrDefaultAsync(s => s.IdUserSeller == sellerId && s.IdUser == userId);

        if (seller == null)
        {
            return null;
        }

        // Generate new URL if name changed
        var newSellerUrl = GenerateSellerUrl(request.SellerName);
        if (seller.SellerUrl != newSellerUrl)
        {
            var urlExists = await _context.UserSellers.AnyAsync(s => s.SellerUrl == newSellerUrl && s.IdUserSeller != sellerId);
            if (urlExists)
            {
                newSellerUrl = $"{newSellerUrl}-{Guid.NewGuid().ToString().Substring(0, 8)}";
            }
            seller.SellerUrl = newSellerUrl;
        }

        seller.SellerName = request.SellerName;
        seller.Description = request.Description;
        seller.PhoneNumber = request.PhoneNumber;
        seller.Address = request.Address;
        seller.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();

        return MapToDto(seller);
    }

    public string GenerateSellerUrl(string sellerName)
    {
        // Convert to lowercase
        var url = sellerName.ToLowerInvariant();
        
        // Replace spaces and special chars with hyphens
        url = Regex.Replace(url, @"[^a-z0-9]+", "-");
        
        // Remove leading/trailing hyphens
        url = url.Trim('-');
        
        // Limit length
        if (url.Length > 50)
        {
            url = url.Substring(0, 50).TrimEnd('-');
        }
        
        return url;
    }

    private string GenerateSellerCode()
    {
        // Generate unique seller code: SELLER-{timestamp}-{random}
        var timestamp = DateTime.UtcNow.ToString("yyyyMMddHHmmss");
        var random = Guid.NewGuid().ToString().Substring(0, 8).ToUpper();
        return $"SELLER-{timestamp}-{random}";
    }

    private SellerDto MapToDto(MsUserSeller seller)
    {
        return new SellerDto
        {
            IdUserSeller = seller.IdUserSeller,
            IdUser = seller.IdUser,
            SellerCode = seller.SellerCode,
            SellerName = seller.SellerName,
            SellerUrl = seller.SellerUrl,
            Description = seller.Description,
            PhoneNumber = seller.PhoneNumber,
            Address = seller.Address,
            IsActive = seller.IsActive,
            CreatedAt = seller.CreatedAt
        };
    }
}

