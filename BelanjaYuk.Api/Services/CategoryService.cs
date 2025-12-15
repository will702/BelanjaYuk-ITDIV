using BelanjaYuk.Api.Data;
using BelanjaYuk.Shared.DTOs.Products;
using Microsoft.EntityFrameworkCore;

namespace BelanjaYuk.Api.Services;

public class CategoryService : ICategoryService
{
    private readonly BelanjaYukDbContext _context;

    public CategoryService(BelanjaYukDbContext context)
    {
        _context = context;
    }

    public async Task<List<CategoryDto>> GetActiveCategoriesAsync()
    {
        var categories = await _context.Categories
            .Where(c => c.IsActive)
            .OrderBy(c => c.CategoryName)
            .Select(c => new CategoryDto
            {
                IdCategory = c.IdCategory,
                CategoryName = c.CategoryName,
                Description = c.Description,
                IsActive = c.IsActive
            })
            .ToListAsync();

        return categories;
    }
}

