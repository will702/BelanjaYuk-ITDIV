using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace BelanjaYuk.WebClient.Pages.Account;

public class LoginModel : PageModel
{
    private readonly IConfiguration _configuration;

    public LoginModel(IConfiguration configuration)
    {
        _configuration = configuration;
    }

    public void OnGet(string? returnUrl = null)
    {
        ViewData["ReturnUrl"] = returnUrl;
        
        // Pass API base URL to JavaScript
        var apiBaseUrl = _configuration["ApiSettings:BaseUrl"] ?? "http://localhost:5244";
        ViewData["ApiBaseUrl"] = $"{apiBaseUrl}/api/v1";
    }
}

