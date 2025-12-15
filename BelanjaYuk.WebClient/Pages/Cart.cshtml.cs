using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace BelanjaYuk.WebClient.Pages;

public class CartModel : PageModel
{
    private readonly IConfiguration _configuration;

    public CartModel(IConfiguration configuration)
    {
        _configuration = configuration;
    }

    public void OnGet()
    {
        var apiBaseUrl = _configuration["ApiSettings:BaseUrl"] ?? "http://localhost:5244";
        ViewData["ApiBaseUrl"] = $"{apiBaseUrl}/api/v1";
    }
}

