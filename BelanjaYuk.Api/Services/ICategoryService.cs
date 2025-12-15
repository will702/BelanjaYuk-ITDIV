using BelanjaYuk.Shared.DTOs.Products;

namespace BelanjaYuk.Api.Services;

public interface ICategoryService
{
    Task<List<CategoryDto>> GetActiveCategoriesAsync();
}

