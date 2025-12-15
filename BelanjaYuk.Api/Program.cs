using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using System.Text;
using BelanjaYuk.Api.Data;
using BelanjaYuk.Api.Services;
using BelanjaYuk.Api.Validators;
using FluentValidation;
using FluentValidation.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container
builder.Services.AddControllers();

// Add FluentValidation
builder.Services.AddFluentValidationAutoValidation();
builder.Services.AddFluentValidationClientsideAdapters();
builder.Services.AddScoped<IValidator<BelanjaYuk.Shared.DTOs.Auth.RegisterRequest>, RegisterRequestValidator>();
builder.Services.AddScoped<IValidator<BelanjaYuk.Shared.DTOs.Auth.LoginRequest>, LoginRequestValidator>();
builder.Services.AddScoped<IValidator<BelanjaYuk.Shared.DTOs.Products.CreateProductRequest>, CreateProductRequestValidator>();
builder.Services.AddScoped<IValidator<BelanjaYuk.Shared.DTOs.Products.UpdateProductRequest>, UpdateProductRequestValidator>();
builder.Services.AddScoped<IValidator<BelanjaYuk.Shared.DTOs.Sellers.CreateSellerRequest>, CreateSellerRequestValidator>();
builder.Services.AddScoped<IValidator<BelanjaYuk.Shared.DTOs.Sellers.UpdateSellerRequest>, UpdateSellerRequestValidator>();
builder.Services.AddScoped<IValidator<BelanjaYuk.Shared.DTOs.Cart.AddCartItemRequest>, AddCartItemRequestValidator>();
builder.Services.AddScoped<IValidator<BelanjaYuk.Shared.DTOs.Cart.UpdateCartItemRequest>, UpdateCartItemRequestValidator>();
builder.Services.AddScoped<IValidator<BelanjaYuk.Shared.DTOs.Cart.CheckoutRequest>, CheckoutRequestValidator>();
builder.Services.AddScoped<IValidator<BelanjaYuk.Shared.DTOs.Orders.SubmitReviewRequest>, SubmitReviewRequestValidator>();

// Configure API versioning - base path /api/v1
builder.Services.Configure<Microsoft.AspNetCore.Http.Json.JsonOptions>(options =>
{
    options.SerializerOptions.PropertyNamingPolicy = null; // Use PascalCase
});

// Add CORS for WebClient
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowWebClient", policy =>
    {
        policy.WithOrigins(
                "https://localhost:5001", 
                "http://localhost:5000",
                "http://localhost:5188",  // WebClient HTTP port
                "https://localhost:7292"   // WebClient HTTPS port
              )
              .AllowAnyHeader()
              .AllowAnyMethod()
              .AllowCredentials();
    });
});

// Configure EF Core with SQL Server
builder.Services.AddDbContext<BelanjaYukDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// Register application services
builder.Services.AddScoped<IPasswordHasher, PasswordHasher>();
builder.Services.AddScoped<IJwtService, JwtService>();
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<IProductService, ProductService>();
builder.Services.AddScoped<ICategoryService, CategoryService>();
builder.Services.AddScoped<ISellerService, SellerService>();
builder.Services.AddScoped<ICartService, CartService>();
builder.Services.AddScoped<IOrderService, OrderService>();

// Configure JWT Authentication
var jwtSecret = builder.Configuration["Jwt:Secret"] ?? "BelanjaYuk-Super-Secret-Key-Change-In-Production-Min-32-Chars";
var jwtIssuer = builder.Configuration["Jwt:Issuer"] ?? "BelanjaYuk.Api";
var jwtAudience = builder.Configuration["Jwt:Audience"] ?? "BelanjaYuk.WebClient";

builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true,
        ValidIssuer = jwtIssuer,
        ValidAudience = jwtAudience,
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSecret))
    };
});

// Add Authorization with roles and policies
builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("Buyer", policy => policy.RequireRole("Buyer"));
    options.AddPolicy("Seller", policy => policy.RequireRole("Seller"));
    
    // Policy for seller to own their resources
    options.AddPolicy("SellerOwnsResource", policy =>
    {
        policy.RequireRole("Seller");
        // Additional validation done in controllers via claim comparison
    });
});

// Configure Swagger/OpenAPI
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "BelanjaYuk API",
        Version = "v1",
        Description = "BelanjaYuk E-commerce API",
        Contact = new OpenApiContact
        {
            Name = "BelanjaYuk Team"
        }
    });

    // Add JWT authentication to Swagger
    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Description = "JWT Authorization header using the Bearer scheme. Enter 'Bearer' [space] and then your token.",
        Name = "Authorization",
        In = ParameterLocation.Header,
        Type = SecuritySchemeType.ApiKey,
        Scheme = "Bearer"
    });

    c.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference
                {
                    Type = ReferenceType.SecurityScheme,
                    Id = "Bearer"
                }
            },
            Array.Empty<string>()
        }
    });
});

var app = builder.Build();

// Seed database on startup (development only)
if (app.Environment.IsDevelopment())
{
    using (var scope = app.Services.CreateScope())
    {
        var dbContext = scope.ServiceProvider.GetRequiredService<BelanjaYukDbContext>();
        try
        {
            SeedData.SeedDatabase(dbContext);
        }
        catch (Exception ex)
        {
            var logger = scope.ServiceProvider.GetRequiredService<ILogger<Program>>();
            logger.LogError(ex, "Error seeding database");
        }
    }
}

// Configure the HTTP request pipeline
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "BelanjaYuk API v1");
        c.RoutePrefix = "swagger";
    });
}

app.UseHttpsRedirection();

app.UseCors("AllowWebClient");

app.UseAuthentication();
app.UseAuthorization();

// Map controllers with /api/v1 prefix
app.MapControllers();

// Health check endpoint (optional - can be moved to a controller)
app.MapGet("/api/v1/health", () => Results.Ok(new { status = "healthy", timestamp = DateTime.UtcNow }))
   .WithName("HealthCheck")
   .AllowAnonymous();

app.Run();
