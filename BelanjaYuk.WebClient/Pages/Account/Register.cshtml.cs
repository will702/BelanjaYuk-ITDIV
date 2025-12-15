using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace BelanjaYuk.WebClient.Pages.Account;

public class RegisterModel : PageModel
{
    private readonly IConfiguration _configuration;

    public RegisterModel(IConfiguration configuration)
    {
        _configuration = configuration;
    }

    public void OnGet()
    {
        // Pass API base URL to JavaScript
        var apiBaseUrl = _configuration["ApiSettings:BaseUrl"] ?? "http://localhost:5244";
        ViewData["ApiBaseUrl"] = $"{apiBaseUrl}/api/v1";
    }
}

