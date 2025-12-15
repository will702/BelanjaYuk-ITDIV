# BelanjaYuk - E-Commerce Platform

Modern e-commerce platform built with .NET 8 with clean API/WebClient separation.

## ✅ Project Status

✅ **Architecture**: UI communicates only via `/api/v1` REST API  
✅ **Build**: Both projects build successfully  
✅ **Swagger**: Available at `/swagger`  
✅ **Authentication**: JWT with Buyer/Seller roles  
✅ **Styling**: Custom BelanjaYuk blue theme (No Bootstrap)  
✅ **Localization**: Indonesian language, IDR currency  
✅ **Testing**: 91 unit tests passing

## 🚀 Quick Start

### Prerequisites

- .NET 8 SDK
- SQL Server (LocalDB, Express, or Docker)

### Setup (5 Steps)

1. **Create Database**

   ```sql
   -- Run Database/Create.sql in SQL Server
   -- Optional: Run Database/Seed.sql for test data
   ```

2. **Update Connection String**
   Edit `BelanjaYuk.Api/appsettings.Development.json`:

   ```json
   {
     "ConnectionStrings": {
       "DefaultConnection": "Server=(localdb)\\mssqllocaldb;Database=belanjayuk;Trusted_Connection=True;TrustServerCertificate=True;MultipleActiveResultSets=true"
     }
   }
   ```

3. **Update API URL** (if needed)
   Edit `BelanjaYuk.WebClient/appsettings.json`:

   ```json
   {
     "ApiSettings": {
       "BaseUrl": "http://localhost:5244"
     }
   }
   ```

4. **Run API** (Terminal 1)

   ```bash
   cd BelanjaYuk.Api
   dotnet run
   ```

   API: `http://localhost:5244` | Swagger: `http://localhost:5244/swagger`

5. **Run WebClient** (Terminal 2)
   ```bash
   cd BelanjaYuk.WebClient
   dotnet run
   ```
   WebClient: `http://localhost:5188`

## 🧪 Test Credentials

**Password for all accounts**: `Password123`

**Sellers:**

- `seller1@belanjayuk.com`
- `seller2@belanjayuk.com`
- `seller3@belanjayuk.com`

**Buyers:**

- `buyer1@belanjayuk.com`
- `buyer2@belanjayuk.com`

## 📋 Project Structure

```
BelanjaYuk/
├── BelanjaYuk.Api/          # RESTful API backend
├── BelanjaYuk.WebClient/    # Frontend (Razor Pages)
├── BelanjaYuk.Shared/       # Shared DTOs
└── Database/                # SQL scripts
```

## 🛠️ Technology Stack

- **.NET 8** - Framework
- **ASP.NET Core Web API** - Backend
- **ASP.NET Core Razor Pages** - Frontend
- **Entity Framework Core 8** - ORM
- **SQL Server** - Database
- **JWT Bearer** - Authentication
- **Swagger/OpenAPI** - API docs

## 📡 API Endpoints

**Base Path**: `/api/v1/`

**Public:**

- `GET /products` - List products (search, category, pagination)
- `GET /products/{id}` - Product details
- `GET /categories` - List categories
- `GET /payments` - Payment methods

**Auth:**

- `POST /auth/register` - Register
- `POST /auth/login` - Login (returns JWT)

**Protected (Require JWT):**

- `GET /cart` - Get cart
- `POST /cart/items` - Add to cart
- `PUT /cart/items/{id}` - Update quantity
- `DELETE /cart/items/{id}` - Remove item
- `POST /cart/checkout` - Checkout
- `GET /orders` - Get orders (date filter)
- `POST /orders/reviews` - Submit review

**Seller Only:**

- `POST /sellers` - Create seller profile
- `GET /sellers/me` - Get my profile
- `POST /sellers/{sellerId}/products` - Create product
- `PUT /sellers/{sellerId}/products/{id}` - Update product
- `DELETE /sellers/{sellerId}/products/{id}` - Delete product

## 🔐 Security

- **Password Hashing**: BCrypt
- **JWT Tokens**: Required for protected endpoints
- **Role-Based Auth**: Buyer/Seller roles
- **CORS**: Configured for WebClient origin

## 📝 Development Rules

1. ❌ **Never** access database directly from WebClient
2. ✅ **Always** use `/api/v1` prefix for API endpoints
3. ✅ **Always** use DTOs (never expose EF entities)
4. ✅ **Always** format currency as IDR
5. ✅ **Always** show ratings as 0.0-5.0 (1 decimal)
6. ✅ **Always** use Indonesian error messages
7. ❌ **Never** use Bootstrap

## 🗄️ Database

**Connection String Format:**

- **LocalDB**: `Server=(localdb)\\mssqllocaldb;Database=belanjayuk;Trusted_Connection=True;TrustServerCertificate=True;MultipleActiveResultSets=true`
- **SQL Server**: `Server=localhost,1433;Database=belanjayuk;User Id=sa;Password=YourPassword;TrustServerCertificate=True;MultipleActiveResultSets=true`

**Seed Data:**

- Runs automatically in Development mode
- Includes 3 sellers, 2 buyers, 12 products, sample transactions

## 🐛 Troubleshooting

**Database Connection Error:**

- Check SQL Server is running
- Verify connection string in `appsettings.Development.json`

**Port Already in Use:**

- Change port in `Properties/launchSettings.json`
- Or kill process: `lsof -ti:5244 | xargs kill -9`

**CORS Error:**

- Check CORS configuration in `BelanjaYuk.Api/Program.cs`
- Restart API after changes

**API Not Accessible:**

- Ensure API is running before WebClient
- Check API base URL in WebClient `appsettings.json`

## 📦 Submission Checklist

- [x] Solution builds without errors
- [x] Database scripts included
- [x] Connection strings use placeholders
- [x] No hardcoded secrets
- [x] All features tested
- [x] Documentation complete

## 📄 License

IT Bootcamp Mini Project
