using BelanjaYuk.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace BelanjaYuk.Api.Data;

public static class SeedData
{
    public static void SeedDatabase(BelanjaYukDbContext context)
    {
        // Ensure database is created
        context.Database.EnsureCreated();

        // Seed only if tables are empty
        if (context.Genders.Any()) return;

        SeedGenders(context);
        SeedCategories(context);
        SeedPayments(context);
        SeedUsersAndSellers(context);
        SeedProducts(context);
        SeedTransactions(context);

        context.SaveChanges();
    }

    private static void SeedGenders(BelanjaYukDbContext context)
    {
        var genders = new List<LtGender>
        {
            new LtGender { IdGender = Guid.Parse("00000000-0000-0000-0000-000000000001"), GenderName = "Laki-laki", IsActive = true },
            new LtGender { IdGender = Guid.Parse("00000000-0000-0000-0000-000000000002"), GenderName = "Perempuan", IsActive = true }
        };

        context.Genders.AddRange(genders);
    }

    private static void SeedCategories(BelanjaYukDbContext context)
    {
        var categories = new List<LtCategory>
        {
            new LtCategory { IdCategory = Guid.Parse("10000000-0000-0000-0000-000000000001"), CategoryName = "Elektronik", IsActive = true },
            new LtCategory { IdCategory = Guid.Parse("10000000-0000-0000-0000-000000000002"), CategoryName = "Pakaian", IsActive = true },
            new LtCategory { IdCategory = Guid.Parse("10000000-0000-0000-0000-000000000003"), CategoryName = "Makanan & Minuman", IsActive = true },
            new LtCategory { IdCategory = Guid.Parse("10000000-0000-0000-0000-000000000004"), CategoryName = "Perabotan", IsActive = true },
            new LtCategory { IdCategory = Guid.Parse("10000000-0000-0000-0000-000000000005"), CategoryName = "Olahraga", IsActive = true },
            new LtCategory { IdCategory = Guid.Parse("10000000-0000-0000-0000-000000000006"), CategoryName = "Kecantikan", IsActive = true }
        };

        context.Categories.AddRange(categories);
    }

    private static void SeedPayments(BelanjaYukDbContext context)
    {
        var payments = new List<LtPayment>
        {
            new LtPayment { IdPayment = Guid.Parse("20000000-0000-0000-0000-000000000001"), PaymentName = "Transfer Bank", IsActive = true },
            new LtPayment { IdPayment = Guid.Parse("20000000-0000-0000-0000-000000000002"), PaymentName = "COD (Cash on Delivery)", IsActive = true }
        };

        context.Payments.AddRange(payments);
    }

    private static void SeedUsersAndSellers(BelanjaYukDbContext context)
    {
        var genderMale = Guid.Parse("00000000-0000-0000-0000-000000000001");
        var genderFemale = Guid.Parse("00000000-0000-0000-0000-000000000002");

        // Demo Sellers (3 sellers)
        var sellers = new List<(MsUser user, MsUserPassword password, MsUserSeller seller)>
        {
            (new MsUser
            {
                IdUser = Guid.Parse("30000000-0000-0000-0000-000000000001"),
                Username = "seller1",
                Email = "seller1@belanjayuk.com",
                FullName = "Ahmad Store Owner",
                PhoneNumber = "081234567890",
                DateOfBirth = new DateTime(1990, 5, 15),
                IdGender = genderMale,
                IsActive = true,
                CreatedAt = DateTime.UtcNow.AddMonths(-6)
            },
            new MsUserPassword
            {
                IdUserPassword = Guid.NewGuid(),
                IdUser = Guid.Parse("30000000-0000-0000-0000-000000000001"),
                PasswordHash = BCrypt.Net.BCrypt.HashPassword("Password123")
            },
            new MsUserSeller
            {
                IdUserSeller = Guid.Parse("40000000-0000-0000-0000-000000000001"),
                IdUser = Guid.Parse("30000000-0000-0000-0000-000000000001"),
                SellerCode = "SELLER-202401010001-ABC12345",
                SellerName = "Ahmad Elektronik",
                SellerUrl = "ahmad-elektronik",
                Description = "Toko elektronik terpercaya dengan berbagai produk elektronik berkualitas tinggi. Kami menyediakan gadget, laptop, smartphone, dan aksesoris elektronik terbaru dengan harga terbaik dan garansi resmi.",
                PhoneNumber = "081234567890",
                Address = "Jl. Raya Sudirman No. 123, Jakarta Pusat, DKI Jakarta",
                IsActive = true,
                CreatedAt = DateTime.UtcNow.AddMonths(-6)
            }),
            (new MsUser
            {
                IdUser = Guid.Parse("30000000-0000-0000-0000-000000000002"),
                Username = "seller2",
                Email = "seller2@belanjayuk.com",
                FullName = "Siti Fashion",
                PhoneNumber = "082345678901",
                DateOfBirth = new DateTime(1988, 8, 20),
                IdGender = genderFemale,
                IsActive = true,
                CreatedAt = DateTime.UtcNow.AddMonths(-4)
            },
            new MsUserPassword
            {
                IdUserPassword = Guid.NewGuid(),
                IdUser = Guid.Parse("30000000-0000-0000-0000-000000000002"),
                PasswordHash = BCrypt.Net.BCrypt.HashPassword("Password123")
            },
            new MsUserSeller
            {
                IdUserSeller = Guid.Parse("40000000-0000-0000-0000-000000000002"),
                IdUser = Guid.Parse("30000000-0000-0000-0000-000000000002"),
                SellerCode = "SELLER-202402010002-DEF67890",
                SellerName = "Siti Fashion Boutique",
                SellerUrl = "siti-fashion-boutique",
                Description = "Boutique fashion modern dengan koleksi pakaian, sepatu, dan aksesoris terkini. Kami mengikuti tren fashion terbaru dan menyediakan produk berkualitas dengan harga terjangkau. Pengiriman cepat ke seluruh Indonesia.",
                PhoneNumber = "082345678901",
                Address = "Jl. Malioboro No. 456, Yogyakarta, DIY",
                IsActive = true,
                CreatedAt = DateTime.UtcNow.AddMonths(-4)
            }),
            (new MsUser
            {
                IdUser = Guid.Parse("30000000-0000-0000-0000-000000000003"),
                Username = "seller3",
                Email = "seller3@belanjayuk.com",
                FullName = "Budi Grocery",
                PhoneNumber = "083456789012",
                DateOfBirth = new DateTime(1985, 3, 10),
                IdGender = genderMale,
                IsActive = true,
                CreatedAt = DateTime.UtcNow.AddMonths(-3)
            },
            new MsUserPassword
            {
                IdUserPassword = Guid.NewGuid(),
                IdUser = Guid.Parse("30000000-0000-0000-0000-000000000003"),
                PasswordHash = BCrypt.Net.BCrypt.HashPassword("Password123")
            },
            new MsUserSeller
            {
                IdUserSeller = Guid.Parse("40000000-0000-0000-0000-000000000003"),
                IdUser = Guid.Parse("30000000-0000-0000-0000-000000000003"),
                SellerCode = "SELLER-202403010003-GHI12345",
                SellerName = "Budi Grocery Store",
                SellerUrl = "budi-grocery-store",
                Description = "Toko bahan makanan lengkap dengan produk lokal dan impor berkualitas. Kami menyediakan beras, minyak, bumbu dapur, dan kebutuhan sehari-hari lainnya. Fresh dan harga murah setiap hari.",
                PhoneNumber = "083456789012",
                Address = "Jl. Ahmad Yani No. 789, Surabaya, Jawa Timur",
                IsActive = true,
                CreatedAt = DateTime.UtcNow.AddMonths(-3)
            })
        };

        foreach (var (user, password, seller) in sellers)
        {
            context.Users.Add(user);
            context.UserPasswords.Add(password);
            context.UserSellers.Add(seller);
        }

        // Demo Buyers (2 buyers)
        var buyers = new List<(MsUser user, MsUserPassword password)>
        {
            (new MsUser
            {
                IdUser = Guid.Parse("50000000-0000-0000-0000-000000000001"),
                Username = "buyer1",
                Email = "buyer1@belanjayuk.com",
                FullName = "John Doe",
                PhoneNumber = "084567890123",
                DateOfBirth = new DateTime(1995, 7, 25),
                IdGender = genderMale,
                IsActive = true,
                CreatedAt = DateTime.UtcNow.AddMonths(-2)
            },
            new MsUserPassword
            {
                IdUserPassword = Guid.NewGuid(),
                IdUser = Guid.Parse("50000000-0000-0000-0000-000000000001"),
                PasswordHash = BCrypt.Net.BCrypt.HashPassword("Password123")
            }),
            (new MsUser
            {
                IdUser = Guid.Parse("50000000-0000-0000-0000-000000000002"),
                Username = "buyer2",
                Email = "buyer2@belanjayuk.com",
                FullName = "Jane Smith",
                PhoneNumber = "085678901234",
                DateOfBirth = new DateTime(1998, 11, 12),
                IdGender = genderFemale,
                IsActive = true,
                CreatedAt = DateTime.UtcNow.AddMonths(-1)
            },
            new MsUserPassword
            {
                IdUserPassword = Guid.NewGuid(),
                IdUser = Guid.Parse("50000000-0000-0000-0000-000000000002"),
                PasswordHash = BCrypt.Net.BCrypt.HashPassword("Password123")
            })
        };

        foreach (var (user, password) in buyers)
        {
            context.Users.Add(user);
            context.UserPasswords.Add(password);
        }
    }

    private static void SeedProducts(BelanjaYukDbContext context)
    {
        var seller1Id = Guid.Parse("40000000-0000-0000-0000-000000000001");
        var seller2Id = Guid.Parse("40000000-0000-0000-0000-000000000002");
        var seller3Id = Guid.Parse("40000000-0000-0000-0000-000000000003");

        var elektronikCat = Guid.Parse("10000000-0000-0000-0000-000000000001");
        var pakaianCat = Guid.Parse("10000000-0000-0000-0000-000000000002");
        var makananCat = Guid.Parse("10000000-0000-0000-0000-000000000003");
        var perabotanCat = Guid.Parse("10000000-0000-0000-0000-000000000004");

        var products = new List<(MsProduct product, List<TrProductImages> images)>
        {
            // Seller 1 - Elektronik (with discounts)
            (new MsProduct
            {
                IdProduct = Guid.Parse("60000000-0000-0000-0000-000000000001"),
                IdCategory = elektronikCat,
                IdUserSeller = seller1Id,
                ProductName = "Smartphone Android 128GB",
                Description = "Smartphone Android terbaru dengan RAM 8GB, kamera 64MP, dan baterai 5000mAh. Dilengkapi dengan layar AMOLED 6.7 inch dan processor octa-core.",
                Price = 3500000,
                DiscountPercent = 15, // 15% discount
                Stock = 25,
                IsActive = true,
                DateIn = DateTime.UtcNow.AddMonths(-2)
            },
            new List<TrProductImages>
            {
                new TrProductImages
                {
                    IdProductImage = Guid.NewGuid(),
                    IdProduct = Guid.Parse("60000000-0000-0000-0000-000000000001"),
                    ImageUrl = "data:image/svg+xml;base64,PHN2ZyB3aWR0aD0iMjAwIiBoZWlnaHQ9IjIwMCIgeG1sbnM9Imh0dHA6Ly93d3cudzMub3JnLzIwMDAvc3ZnIj48cmVjdCB3aWR0aD0iMjAwIiBoZWlnaHQ9IjIwMCIgZmlsbD0iIzAwNjZkYyIvPjx0ZXh0IHg9IjUwJSIgeT0iNTAlIiBmb250LXNpemU9IjE0IiBmaWxsPSJ3aGl0ZSIgdGV4dC1hbmNob3I9Im1pZGRsZSIgZHk9Ii4zZW0iPlNtYXJ0cGhvbmU8L3RleHQ+PC9zdmc+",
                    ImageName = "smartphone.jpg",
                    DisplayOrder = 1,
                    IsPrimary = true,
                    CreatedAt = DateTime.UtcNow.AddMonths(-2)
                }
            }),
            (new MsProduct
            {
                IdProduct = Guid.Parse("60000000-0000-0000-0000-000000000002"),
                IdCategory = elektronikCat,
                IdUserSeller = seller1Id,
                ProductName = "Laptop Gaming 16GB RAM",
                Description = "Laptop gaming dengan processor Intel i7, GPU RTX 3060, RAM 16GB, SSD 512GB. Cocok untuk gaming dan produktivitas.",
                Price = 15000000,
                DiscountAmount = 2000000, // Fixed discount
                Stock = 8,
                IsActive = true,
                DateIn = DateTime.UtcNow.AddMonths(-1)
            },
            new List<TrProductImages>
            {
                new TrProductImages
                {
                    IdProductImage = Guid.NewGuid(),
                    IdProduct = Guid.Parse("60000000-0000-0000-0000-000000000002"),
                    ImageUrl = "data:image/svg+xml;base64,PHN2ZyB3aWR0aD0iMjAwIiBoZWlnaHQ9IjIwMCIgeG1sbnM9Imh0dHA6Ly93d3cudzMub3JnLzIwMDAvc3ZnIj48cmVjdCB3aWR0aD0iMjAwIiBoZWlnaHQ9IjIwMCIgZmlsbD0iIzMzMzMzMyIvPjx0ZXh0IHg9IjUwJSIgeT0iNTAlIiBmb250LXNpemU9IjE0IiBmaWxsPSJ3aGl0ZSIgdGV4dC1hbmNob3I9Im1pZGRsZSIgZHk9Ii4zZW0iPkxhcHRvcDwvdGV4dD48L3N2Zz4=",
                    ImageName = "laptop.jpg",
                    DisplayOrder = 1,
                    IsPrimary = true,
                    CreatedAt = DateTime.UtcNow.AddMonths(-1)
                }
            }),
            (new MsProduct
            {
                IdProduct = Guid.Parse("60000000-0000-0000-0000-000000000003"),
                IdCategory = elektronikCat,
                IdUserSeller = seller1Id,
                ProductName = "Wireless Headphones",
                Description = "Headphone nirkabel dengan noise cancellation, baterai tahan 30 jam, dan kualitas suara premium.",
                Price = 1200000,
                DiscountPercent = 10,
                Stock = 50,
                IsActive = true,
                DateIn = DateTime.UtcNow.AddDays(-10)
            },
            new List<TrProductImages>
            {
                new TrProductImages
                {
                    IdProductImage = Guid.NewGuid(),
                    IdProduct = Guid.Parse("60000000-0000-0000-0000-000000000003"),
                    ImageUrl = "data:image/svg+xml;base64,PHN2ZyB3aWR0aD0iMjAwIiBoZWlnaHQ9IjIwMCIgeG1sbnM9Imh0dHA6Ly93d3cudzMub3JnLzIwMDAvc3ZnIj48cmVjdCB3aWR0aD0iMjAwIiBoZWlnaHQ9IjIwMCIgZmlsbD0iIzY2NjY2NiIvPjx0ZXh0IHg9IjUwJSIgeT0iNTAlIiBmb250LXNpemU9IjE0IiBmaWxsPSJ3aGl0ZSIgdGV4dC1hbmNob3I9Im1pZGRsZSIgZHk9Ii4zZW0iPkhlYWRwaG9uZTwvdGV4dD48L3N2Zz4=",
                    ImageName = "headphone.jpg",
                    DisplayOrder = 1,
                    IsPrimary = true,
                    CreatedAt = DateTime.UtcNow.AddDays(-10)
                }
            }),

            // Seller 2 - Pakaian
            (new MsProduct
            {
                IdProduct = Guid.Parse("60000000-0000-0000-0000-000000000004"),
                IdCategory = pakaianCat,
                IdUserSeller = seller2Id,
                ProductName = "Kemeja Formal Pria",
                Description = "Kemeja formal pria dari bahan katun premium, tidak mudah kusut, dan nyaman digunakan.",
                Price = 450000,
                DiscountPercent = 20,
                Stock = 30,
                IsActive = true,
                DateIn = DateTime.UtcNow.AddMonths(-2)
            },
            new List<TrProductImages>
            {
                new TrProductImages
                {
                    IdProductImage = Guid.NewGuid(),
                    IdProduct = Guid.Parse("60000000-0000-0000-0000-000000000004"),
                    ImageUrl = "data:image/svg+xml;base64,PHN2ZyB3aWR0aD0iMjAwIiBoZWlnaHQ9IjIwMCIgeG1sbnM9Imh0dHA6Ly93d3cudzMub3JnLzIwMDAvc3ZnIj48cmVjdCB3aWR0aD0iMjAwIiBoZWlnaHQ9IjIwMCIgZmlsbD0iI2ZmZmZmZiIvPjx0ZXh0IHg9IjUwJSIgeT0iNTAlIiBmb250LXNpemU9IjEyIiBmaWxsPSIjMzMzIiB0ZXh0LWFuY2hvcj0ibWlkZGxlIiBkeT0iLjNlbSI+S2VtZWphPC90ZXh0Pjwvc3ZnPg==",
                    ImageName = "kemeja.jpg",
                    DisplayOrder = 1,
                    IsPrimary = true,
                    CreatedAt = DateTime.UtcNow.AddMonths(-2)
                }
            }),
            (new MsProduct
            {
                IdProduct = Guid.Parse("60000000-0000-0000-0000-000000000005"),
                IdCategory = pakaianCat,
                IdUserSeller = seller2Id,
                ProductName = "Dress Wanita Elegant",
                Description = "Dress wanita elegant dengan model A-line, bahan chiffon premium, tersedia berbagai ukuran.",
                Price = 650000,
                Stock = 20,
                IsActive = true,
                DateIn = DateTime.UtcNow.AddMonths(-1)
            },
            new List<TrProductImages>
            {
                new TrProductImages
                {
                    IdProductImage = Guid.NewGuid(),
                    IdProduct = Guid.Parse("60000000-0000-0000-0000-000000000005"),
                    ImageUrl = "data:image/svg+xml;base64,PHN2ZyB3aWR0aD0iMjAwIiBoZWlnaHQ9IjIwMCIgeG1sbnM9Imh0dHA6Ly93d3cudzMub3JnLzIwMDAvc3ZnIj48cmVjdCB3aWR0aD0iMjAwIiBoZWlnaHQ9IjIwMCIgZmlsbD0iI2ZmNmZiZiIvPjx0ZXh0IHg9IjUwJSIgeT0iNTAlIiBmb250LXNpemU9IjEyIiBmaWxsPSIjMzMzIiB0ZXh0LWFuY2hvcj0ibWlkZGxlIiBkeT0iLjNlbSI+RHJlc3M8L3RleHQ+PC9zdmc+",
                    ImageName = "dress.jpg",
                    DisplayOrder = 1,
                    IsPrimary = true,
                    CreatedAt = DateTime.UtcNow.AddMonths(-1)
                }
            }),
            (new MsProduct
            {
                IdProduct = Guid.Parse("60000000-0000-0000-0000-000000000006"),
                IdCategory = pakaianCat,
                IdUserSeller = seller2Id,
                ProductName = "Sepatu Sneakers Premium",
                Description = "Sepatu sneakers premium dengan sol karet anti slip, bahan mesh breathable, dan desain modern.",
                Price = 850000,
                DiscountPercent = 25,
                Stock = 15,
                IsActive = true,
                DateIn = DateTime.UtcNow.AddDays(-15)
            },
            new List<TrProductImages>
            {
                new TrProductImages
                {
                    IdProductImage = Guid.NewGuid(),
                    IdProduct = Guid.Parse("60000000-0000-0000-0000-000000000006"),
                    ImageUrl = "data:image/svg+xml;base64,PHN2ZyB3aWR0aD0iMjAwIiBoZWlnaHQ9IjIwMCIgeG1sbnM9Imh0dHA6Ly93d3cudzMub3JnLzIwMDAvc3ZnIj48cmVjdCB3aWR0aD0iMjAwIiBoZWlnaHQ9IjIwMCIgZmlsbD0iI2ZmZmYwMCIvPjx0ZXh0IHg9IjUwJSIgeT0iNTAlIiBmb250LXNpemU9IjEyIiBmaWxsPSIjMzMzIiB0ZXh0LWFuY2hvcj0ibWlkZGxlIiBkeT0iLjNlbSI+U2VwYXR1PC90ZXh0Pjwvc3ZnPg==",
                    ImageName = "sepatu.jpg",
                    DisplayOrder = 1,
                    IsPrimary = true,
                    CreatedAt = DateTime.UtcNow.AddDays(-15)
                }
            }),

            // Seller 3 - Makanan
            (new MsProduct
            {
                IdProduct = Guid.Parse("60000000-0000-0000-0000-000000000007"),
                IdCategory = makananCat,
                IdUserSeller = seller3Id,
                ProductName = "Beras Premium 5 kg",
                Description = "Beras premium kualitas terbaik, pulen dan wangi. Cocok untuk konsumsi sehari-hari keluarga.",
                Price = 75000,
                Stock = 100,
                IsActive = true,
                DateIn = DateTime.UtcNow.AddMonths(-3)
            },
            new List<TrProductImages>
            {
                new TrProductImages
                {
                    IdProductImage = Guid.NewGuid(),
                    IdProduct = Guid.Parse("60000000-0000-0000-0000-000000000007"),
                    ImageUrl = "data:image/svg+xml;base64,PHN2ZyB3aWR0aD0iMjAwIiBoZWlnaHQ9IjIwMCIgeG1sbnM9Imh0dHA6Ly93d3cudzMub3JnLzIwMDAvc3ZnIj48cmVjdCB3aWR0aD0iMjAwIiBoZWlnaHQ9IjIwMCIgZmlsbD0iI2ZmZmRmNyIvPjx0ZXh0IHg9IjUwJSIgeT0iNTAlIiBmb250LXNpemU9IjEyIiBmaWxsPSIjMzMzIiB0ZXh0LWFuY2hvcj0ibWlkZGxlIiBkeT0iLjNlbSI+QmVyYXM8L3RleHQ+PC9zdmc+",
                    ImageName = "beras.jpg",
                    DisplayOrder = 1,
                    IsPrimary = true,
                    CreatedAt = DateTime.UtcNow.AddMonths(-3)
                }
            }),
            (new MsProduct
            {
                IdProduct = Guid.Parse("60000000-0000-0000-0000-000000000008"),
                IdCategory = makananCat,
                IdUserSeller = seller3Id,
                ProductName = "Minyak Goreng 2 Liter",
                Description = "Minyak goreng berkualitas tinggi, tidak mudah beku, dan sehat untuk keluarga.",
                Price = 35000,
                DiscountAmount = 5000,
                Stock = 200,
                IsActive = true,
                DateIn = DateTime.UtcNow.AddMonths(-2)
            },
            new List<TrProductImages>
            {
                new TrProductImages
                {
                    IdProductImage = Guid.NewGuid(),
                    IdProduct = Guid.Parse("60000000-0000-0000-0000-000000000008"),
                    ImageUrl = "data:image/svg+xml;base64,PHN2ZyB3aWR0aD0iMjAwIiBoZWlnaHQ9IjIwMCIgeG1sbnM9Imh0dHA6Ly93d3cudzMub3JnLzIwMDAvc3ZnIj48cmVjdCB3aWR0aD0iMjAwIiBoZWlnaHQ9IjIwMCIgZmlsbD0iI2ZmZGYwMCIvPjx0ZXh0IHg9IjUwJSIgeT0iNTAlIiBmb250LXNpemU9IjEyIiBmaWxsPSIjMzMzIiB0ZXh0LWFuY2hvcj0ibWlkZGxlIiBkeT0iLjNlbSI+TWlueWFrPC90ZXh0Pjwvc3ZnPg==",
                    ImageName = "minyak.jpg",
                    DisplayOrder = 1,
                    IsPrimary = true,
                    CreatedAt = DateTime.UtcNow.AddMonths(-2)
                }
            }),
            (new MsProduct
            {
                IdProduct = Guid.Parse("60000000-0000-0000-0000-000000000009"),
                IdCategory = makananCat,
                IdUserSeller = seller3Id,
                ProductName = "Gula Pasir Premium 1 kg",
                Description = "Gula pasir premium kualitas terbaik, kristal halus, dan manis alami.",
                Price = 18000,
                DiscountPercent = 10,
                Stock = 150,
                IsActive = true,
                DateIn = DateTime.UtcNow.AddDays(-20)
            },
            new List<TrProductImages>
            {
                new TrProductImages
                {
                    IdProductImage = Guid.NewGuid(),
                    IdProduct = Guid.Parse("60000000-0000-0000-0000-000000000009"),
                    ImageUrl = "data:image/svg+xml;base64,PHN2ZyB3aWR0aD0iMjAwIiBoZWlnaHQ9IjIwMCIgeG1sbnM9Imh0dHA6Ly93d3cudzMub3JnLzIwMDAvc3ZnIj48cmVjdCB3aWR0aD0iMjAwIiBoZWlnaHQ9IjIwMCIgZmlsbD0iI2ZmZmZmZiIvPjx0ZXh0IHg9IjUwJSIgeT0iNTAlIiBmb250LXNpemU9IjEyIiBmaWxsPSIjMzMzIiB0ZXh0LWFuY2hvcj0ibWlkZGxlIiBkeT0iLjNlbSI+R3VsYTwvdGV4dD48L3N2Zz4=",
                    ImageName = "gula.jpg",
                    DisplayOrder = 1,
                    IsPrimary = true,
                    CreatedAt = DateTime.UtcNow.AddDays(-20)
                }
            }),

            // More products
            (new MsProduct
            {
                IdProduct = Guid.Parse("60000000-0000-0000-0000-000000000010"),
                IdCategory = elektronikCat,
                IdUserSeller = seller1Id,
                ProductName = "Power Bank 20000mAh",
                Description = "Power bank dengan kapasitas besar, fast charging, dan desain ringkas.",
                Price = 450000,
                DiscountPercent = 12,
                Stock = 40,
                IsActive = true,
                DateIn = DateTime.UtcNow.AddDays(-5)
            },
            new List<TrProductImages>
            {
                new TrProductImages
                {
                    IdProductImage = Guid.NewGuid(),
                    IdProduct = Guid.Parse("60000000-0000-0000-0000-000000000010"),
                    ImageUrl = "data:image/svg+xml;base64,PHN2ZyB3aWR0aD0iMjAwIiBoZWlnaHQ9IjIwMCIgeG1sbnM9Imh0dHA6Ly93d3cudzMub3JnLzIwMDAvc3ZnIj48cmVjdCB3aWR0aD0iMjAwIiBoZWlnaHQ9IjIwMCIgZmlsbD0iIzAwNjZkYyIvPjx0ZXh0IHg9IjUwJSIgeT0iNTAlIiBmb250LXNpemU9IjEyIiBmaWxsPSJ3aGl0ZSIgdGV4dC1hbmNob3I9Im1pZGRsZSIgZHk9Ii4zZW0iPlBvd2VyIEJhbms8L3RleHQ+PC9zdmc+",
                    ImageName = "powerbank.jpg",
                    DisplayOrder = 1,
                    IsPrimary = true,
                    CreatedAt = DateTime.UtcNow.AddDays(-5)
                }
            }),
            (new MsProduct
            {
                IdProduct = Guid.Parse("60000000-0000-0000-0000-000000000011"),
                IdCategory = pakaianCat,
                IdUserSeller = seller2Id,
                ProductName = "Jaket Hoodie Unisex",
                Description = "Jaket hoodie unisex dengan bahan fleece lembut, tersedia berbagai warna, dan cocok untuk casual wear.",
                Price = 550000,
                DiscountAmount = 75000,
                Stock = 25,
                IsActive = true,
                DateIn = DateTime.UtcNow.AddDays(-7)
            },
            new List<TrProductImages>
            {
                new TrProductImages
                {
                    IdProductImage = Guid.NewGuid(),
                    IdProduct = Guid.Parse("60000000-0000-0000-0000-000000000011"),
                    ImageUrl = "data:image/svg+xml;base64,PHN2ZyB3aWR0aD0iMjAwIiBoZWlnaHQ9IjIwMCIgeG1sbnM9Imh0dHA6Ly93d3cudzMub3JnLzIwMDAvc3ZnIj48cmVjdCB3aWR0aD0iMjAwIiBoZWlnaHQ9IjIwMCIgZmlsbD0iIzMzMzMzMyIvPjx0ZXh0IHg9IjUwJSIgeT0iNTAlIiBmb250LXNpemU9IjEyIiBmaWxsPSJ3aGl0ZSIgdGV4dC1hbmNob3I9Im1pZGRsZSIgZHk9Ii4zZW0iPkpha2V0PC90ZXh0Pjwvc3ZnPg==",
                    ImageName = "jaket.jpg",
                    DisplayOrder = 1,
                    IsPrimary = true,
                    CreatedAt = DateTime.UtcNow.AddDays(-7)
                }
            }),
            (new MsProduct
            {
                IdProduct = Guid.Parse("60000000-0000-0000-0000-000000000012"),
                IdCategory = makananCat,
                IdUserSeller = seller3Id,
                ProductName = "Susu UHT 1 Liter",
                Description = "Susu UHT segar dengan kemasan praktis, kaya kalsium dan protein, cocok untuk seluruh keluarga.",
                Price = 28000,
                Stock = 80,
                IsActive = true,
                DateIn = DateTime.UtcNow.AddDays(-12)
            },
            new List<TrProductImages>
            {
                new TrProductImages
                {
                    IdProductImage = Guid.NewGuid(),
                    IdProduct = Guid.Parse("60000000-0000-0000-0000-000000000012"),
                    ImageUrl = "data:image/svg+xml;base64,PHN2ZyB3aWR0aD0iMjAwIiBoZWlnaHQ9IjIwMCIgeG1sbnM9Imh0dHA6Ly93d3cudzMub3JnLzIwMDAvc3ZnIj48cmVjdCB3aWR0aD0iMjAwIiBoZWlnaHQ9IjIwMCIgZmlsbD0iI2ZmZmZmZiIvPjx0ZXh0IHg9IjUwJSIgeT0iNTAlIiBmb250LXNpemU9IjEyIiBmaWxsPSIjMzMzIiB0ZXh0LWFuY2hvcj0ibWlkZGxlIiBkeT0iLjNlbSI+U3VzdTwvdGV4dD48L3N2Zz4=",
                    ImageName = "susu.jpg",
                    DisplayOrder = 1,
                    IsPrimary = true,
                    CreatedAt = DateTime.UtcNow.AddDays(-12)
                }
            })
        };

        foreach (var (product, images) in products)
        {
            context.Products.Add(product);
            context.ProductImages.AddRange(images);
        }
    }

    private static void SeedTransactions(BelanjaYukDbContext context)
    {
        var buyer1Id = Guid.Parse("50000000-0000-0000-0000-000000000001");
        var buyer2Id = Guid.Parse("50000000-0000-0000-0000-000000000002");
        var transferPayment = Guid.Parse("20000000-0000-0000-0000-000000000001");
        var codPayment = Guid.Parse("20000000-0000-0000-0000-000000000002");

        // Transaction 1 - Buyer 1
        var transaction1 = new TrBuyerTransaction
        {
            IdTransaction = Guid.Parse("70000000-0000-0000-0000-000000000001"),
            IdUser = buyer1Id,
            IdPayment = transferPayment,
            TransactionNumber = "TRX-202411010001-1234",
            TransactionDate = DateTime.UtcNow.AddDays(-30),
            TotalAmount = 4000000, // After discount
            Status = "Completed",
            CreatedAt = DateTime.UtcNow.AddDays(-30)
        };

        var detail1 = new TrBuyerTransactionDetail
        {
            IdTransactionDetail = Guid.Parse("80000000-0000-0000-0000-000000000001"),
            IdTransaction = transaction1.IdTransaction,
            IdProduct = Guid.Parse("60000000-0000-0000-0000-000000000001"), // Smartphone
            Qty = 1,
            Price = 3500000,
            DiscountPercent = 15,
            FinalPrice = 2975000 // 3500000 * 0.85
        };

        var detail2 = new TrBuyerTransactionDetail
        {
            IdTransactionDetail = Guid.Parse("80000000-0000-0000-0000-000000000002"),
            IdTransaction = transaction1.IdTransaction,
            IdProduct = Guid.Parse("60000000-0000-0000-0000-000000000010"), // Power Bank
            Qty = 2,
            Price = 450000,
            DiscountPercent = 12,
            FinalPrice = 396000 // 450000 * 0.88
        };

        // Transaction 2 - Buyer 2
        var transaction2 = new TrBuyerTransaction
        {
            IdTransaction = Guid.Parse("70000000-0000-0000-0000-000000000002"),
            IdUser = buyer2Id,
            IdPayment = codPayment,
            TransactionNumber = "TRX-202411150002-5678",
            TransactionDate = DateTime.UtcNow.AddDays(-15),
            TotalAmount = 1100000,
            Status = "Completed",
            CreatedAt = DateTime.UtcNow.AddDays(-15)
        };

        var detail3 = new TrBuyerTransactionDetail
        {
            IdTransactionDetail = Guid.Parse("80000000-0000-0000-0000-000000000003"),
            IdTransaction = transaction2.IdTransaction,
            IdProduct = Guid.Parse("60000000-0000-0000-0000-000000000005"), // Dress
            Qty = 1,
            Price = 650000,
            FinalPrice = 650000
        };

        var detail4 = new TrBuyerTransactionDetail
        {
            IdTransactionDetail = Guid.Parse("80000000-0000-0000-0000-000000000004"),
            IdTransaction = transaction2.IdTransaction,
            IdProduct = Guid.Parse("60000000-0000-0000-0000-000000000008"), // Minyak
            Qty = 3,
            Price = 35000,
            DiscountAmount = 5000,
            FinalPrice = 30000 // 35000 - 5000
        };

        // Transaction 3 - Buyer 1
        var transaction3 = new TrBuyerTransaction
        {
            IdTransaction = Guid.Parse("70000000-0000-0000-0000-000000000003"),
            IdUser = buyer1Id,
            IdPayment = transferPayment,
            TransactionNumber = "TRX-202411200003-9012",
            TransactionDate = DateTime.UtcNow.AddDays(-10),
            TotalAmount = 1372500,
            Status = "Completed",
            CreatedAt = DateTime.UtcNow.AddDays(-10)
        };

        var detail5 = new TrBuyerTransactionDetail
        {
            IdTransactionDetail = Guid.Parse("80000000-0000-0000-0000-000000000005"),
            IdTransaction = transaction3.IdTransaction,
            IdProduct = Guid.Parse("60000000-0000-0000-0000-000000000004"), // Kemeja
            Qty = 2,
            Price = 450000,
            DiscountPercent = 20,
            FinalPrice = 360000 // 450000 * 0.8
        };

        var detail6 = new TrBuyerTransactionDetail
        {
            IdTransactionDetail = Guid.Parse("80000000-0000-0000-0000-000000000006"),
            IdTransaction = transaction3.IdTransaction,
            IdProduct = Guid.Parse("60000000-0000-0000-0000-000000000006"), // Sepatu
            Qty = 1,
            Price = 850000,
            DiscountPercent = 25,
            FinalPrice = 637500 // 850000 * 0.75
        };

        var detail7 = new TrBuyerTransactionDetail
        {
            IdTransactionDetail = Guid.Parse("80000000-0000-0000-0000-000000000007"),
            IdTransaction = transaction3.IdTransaction,
            IdProduct = Guid.Parse("60000000-0000-0000-0000-000000000007"), // Beras
            Qty = 5,
            Price = 75000,
            FinalPrice = 75000
        };

        context.BuyerTransactions.Add(transaction1);
        context.BuyerTransactionDetails.Add(detail1);
        context.BuyerTransactionDetails.Add(detail2);

        context.BuyerTransactions.Add(transaction2);
        context.BuyerTransactionDetails.Add(detail3);
        context.BuyerTransactionDetails.Add(detail4);

        context.BuyerTransactions.Add(transaction3);
        context.BuyerTransactionDetails.Add(detail5);
        context.BuyerTransactionDetails.Add(detail6);
        context.BuyerTransactionDetails.Add(detail7);
    }
}

