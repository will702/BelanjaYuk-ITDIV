using BelanjaYuk.Api.Controllers;
using BelanjaYuk.Api.Services;
using BelanjaYuk.Shared.DTOs;
using BelanjaYuk.Shared.DTOs.Products;
using Microsoft.AspNetCore.Mvc;

namespace BelanjaYuk.Api.Controllers;

[ApiController]
[Route("api/v1/categories")]
public class CategoriesController : BaseApiController
{
    private readonly ICategoryService _categoryService;

    public CategoriesController(ICategoryService categoryService)
    {
        _categoryService = categoryService;
    }

    /// <summary>
    /// Get all active categories
    /// </summary>
    [HttpGet]
    [ProducesResponseType(typeof(List<CategoryDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetCategories()
    {
        var categories = await _categoryService.GetActiveCategoriesAsync();
        
        return Ok(new BaseResponse<List<CategoryDto>>
        {
            Success = true,
            Data = categories
        });
    }
}

