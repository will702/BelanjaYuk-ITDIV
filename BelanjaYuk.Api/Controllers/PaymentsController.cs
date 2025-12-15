using BelanjaYuk.Api.Controllers;
using BelanjaYuk.Api.Data;
using BelanjaYuk.Shared.DTOs;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BelanjaYuk.Api.Controllers;

[ApiController]
[Route("api/v1/payments")]
public class PaymentsController : BaseApiController
{
    private readonly BelanjaYukDbContext _context;
    private readonly ILogger<PaymentsController> _logger;

    public PaymentsController(BelanjaYukDbContext context, ILogger<PaymentsController> logger)
    {
        _context = context;
        _logger = logger;
    }

    /// <summary>
    /// Get all active payment methods
    /// </summary>
    [HttpGet]
    [ProducesResponseType(typeof(List<object>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetPayments()
    {
        var payments = await _context.Payments
            .Where(p => p.IsActive)
            .OrderBy(p => p.PaymentName)
            .Select(p => new
            {
                p.IdPayment,
                p.PaymentName,
                p.IsActive
            })
            .ToListAsync();

        return Ok(new BaseResponse<List<object>>
        {
            Success = true,
            Data = payments.Cast<object>().ToList()
        });
    }
}

