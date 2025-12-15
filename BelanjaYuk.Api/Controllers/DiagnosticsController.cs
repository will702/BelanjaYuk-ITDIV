using BelanjaYuk.Api.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BelanjaYuk.Api.Controllers;

[ApiController]
[Route("api/v1/diagnostics")]
public class DiagnosticsController : BaseApiController
{
    private readonly BelanjaYukDbContext _context;
    private readonly IConfiguration _configuration;
    private readonly ILogger<DiagnosticsController> _logger;

    public DiagnosticsController(
        BelanjaYukDbContext context,
        IConfiguration configuration,
        ILogger<DiagnosticsController> logger)
    {
        _context = context;
        _configuration = configuration;
        _logger = logger;
    }

    /// <summary>
    /// Get genders list
    /// </summary>
    [HttpGet("genders")]
    [ProducesResponseType(typeof(List<object>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetGenders()
    {
        var genders = await _context.Genders
            .Where(g => g.IsActive)
            .OrderBy(g => g.GenderName)
            .Select(g => new
            {
                g.IdGender,
                g.GenderName,
                g.IsActive
            })
            .ToListAsync();

        return Ok(new BelanjaYuk.Shared.DTOs.BaseResponse<List<object>>
        {
            Success = true,
            Data = genders.Cast<object>().ToList()
        });
    }

    /// <summary>
    /// Check database connection and seed data
    /// </summary>
    [HttpGet("database")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> CheckDatabase()
    {
        try
        {
            // Test connection
            var canConnect = await _context.Database.CanConnectAsync();
            
            if (!canConnect)
            {
                return Ok(new
                {
                    status = "error",
                    message = "Cannot connect to database",
                    connectionString = _configuration.GetConnectionString("DefaultConnection")?.Replace("Password=.*;", "Password=***;")
                });
            }

            // Check genders
            var genders = await _context.Genders
                .Where(g => g.IsActive)
                .Select(g => new { g.IdGender, g.GenderName })
                .ToListAsync();

            // Check if any users exist
            var userCount = await _context.Users.CountAsync();

            return Ok(new
            {
                status = "ok",
                message = "Database connection successful",
                genders = genders,
                userCount = userCount,
                connectionInfo = new
                {
                    database = _context.Database.GetDbConnection().Database,
                    server = _context.Database.GetDbConnection().DataSource
                }
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Database diagnostic failed");
            return StatusCode(500, new
            {
                status = "error",
                message = ex.Message,
                stackTrace = ex.StackTrace
            });
        }
    }
}

