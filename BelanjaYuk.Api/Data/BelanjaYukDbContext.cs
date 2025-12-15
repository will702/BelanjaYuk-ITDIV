using Microsoft.EntityFrameworkCore;
using BelanjaYuk.Api.Models;

namespace BelanjaYuk.Api.Data;

public class BelanjaYukDbContext : DbContext
{
    public BelanjaYukDbContext(DbContextOptions<BelanjaYukDbContext> options)
        : base(options)
    {
    }

    // Lookup Tables
    public DbSet<LtGender> Genders { get; set; }
    public DbSet<LtCategory> Categories { get; set; }
    public DbSet<LtPayment> Payments { get; set; }

    // Master Tables
    public DbSet<MsUser> Users { get; set; }
    public DbSet<MsUserPassword> UserPasswords { get; set; }
    public DbSet<MsUserSeller> UserSellers { get; set; }
    public DbSet<MsProduct> Products { get; set; }

    // Transaction Tables
    public DbSet<TrHomeAddress> HomeAddresses { get; set; }
    public DbSet<TrProductImages> ProductImages { get; set; }
    public DbSet<TrBuyerCart> BuyerCarts { get; set; }
    public DbSet<TrBuyerTransaction> BuyerTransactions { get; set; }
    public DbSet<TrBuyerTransactionDetail> BuyerTransactionDetails { get; set; }
    public DbSet<TrProductReview> ProductReviews { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Configure table names to match SQL Server schema
        modelBuilder.Entity<LtGender>().ToTable("LtGender");
        modelBuilder.Entity<LtCategory>().ToTable("LtCategory");
        modelBuilder.Entity<LtPayment>().ToTable("LtPayment");
        modelBuilder.Entity<MsUser>().ToTable("MsUser");
        modelBuilder.Entity<MsUserPassword>().ToTable("MsUserPassword");
        modelBuilder.Entity<MsUserSeller>().ToTable("MsUserSeller");
        modelBuilder.Entity<MsProduct>().ToTable("MsProduct");
        modelBuilder.Entity<TrProductImages>().ToTable("TrProductImages");
        modelBuilder.Entity<TrHomeAddress>().ToTable("TrHomeAddress");
        modelBuilder.Entity<TrBuyerCart>().ToTable("TrBuyerCart");
        modelBuilder.Entity<TrBuyerTransaction>().ToTable("TrBuyerTransaction");
        modelBuilder.Entity<TrBuyerTransactionDetail>().ToTable("TrBuyerTransactionDetail");
        modelBuilder.Entity<TrProductReview>().ToTable("TrProductReview");

        // Configure GUID primary keys as string (NVARCHAR(36))
        ConfigureGuidKeys(modelBuilder);

        // Configure relationships
        ConfigureRelationships(modelBuilder);

        // Configure indexes and unique constraints
        ConfigureIndexes(modelBuilder);

        // Configure decimal precision for monetary values
        ConfigureDecimalPrecision(modelBuilder);

        // Seed data
        SeedData(modelBuilder);
    }

    private void ConfigureDecimalPrecision(ModelBuilder modelBuilder)
    {
        // MsProduct decimal properties
        modelBuilder.Entity<MsProduct>()
            .Property(p => p.Price)
            .HasPrecision(18, 2);

        modelBuilder.Entity<MsProduct>()
            .Property(p => p.DiscountPercent)
            .HasPrecision(5, 2); // Max 999.99%

        modelBuilder.Entity<MsProduct>()
            .Property(p => p.DiscountAmount)
            .HasPrecision(18, 2);

        modelBuilder.Entity<MsProduct>()
            .Property(p => p.Rating)
            .HasPrecision(3, 1); // 0.0 to 5.0 with 1 decimal

        // TrBuyerTransaction decimal properties
        modelBuilder.Entity<TrBuyerTransaction>()
            .Property(t => t.TotalAmount)
            .HasPrecision(18, 2);

        // TrBuyerTransactionDetail decimal properties
        modelBuilder.Entity<TrBuyerTransactionDetail>()
            .Property(d => d.Price)
            .HasPrecision(18, 2);

        modelBuilder.Entity<TrBuyerTransactionDetail>()
            .Property(d => d.DiscountPercent)
            .HasPrecision(5, 2);

        modelBuilder.Entity<TrBuyerTransactionDetail>()
            .Property(d => d.DiscountAmount)
            .HasPrecision(18, 2);

        modelBuilder.Entity<TrBuyerTransactionDetail>()
            .Property(d => d.FinalPrice)
            .HasPrecision(18, 2);
    }

    private void ConfigureGuidKeys(ModelBuilder modelBuilder)
    {
        // Configure primary keys first
        modelBuilder.Entity<LtGender>().HasKey(x => x.IdGender);
        modelBuilder.Entity<LtCategory>().HasKey(x => x.IdCategory);
        modelBuilder.Entity<LtPayment>().HasKey(x => x.IdPayment);
        modelBuilder.Entity<MsUser>().HasKey(x => x.IdUser);
        modelBuilder.Entity<MsUserPassword>().HasKey(x => x.IdUserPassword);
        modelBuilder.Entity<MsUserSeller>().HasKey(x => x.IdUserSeller);
        modelBuilder.Entity<MsProduct>().HasKey(x => x.IdProduct);
        modelBuilder.Entity<TrProductImages>().HasKey(x => x.IdProductImage);
        modelBuilder.Entity<TrHomeAddress>().HasKey(x => x.IdHomeAddress);
        modelBuilder.Entity<TrBuyerCart>().HasKey(x => x.IdCart);
        modelBuilder.Entity<TrBuyerTransaction>().HasKey(x => x.IdTransaction);
        modelBuilder.Entity<TrBuyerTransactionDetail>().HasKey(x => x.IdTransactionDetail);
        modelBuilder.Entity<TrProductReview>().HasKey(x => x.IdReview);

        // Configure all Guid properties to be stored as NVARCHAR(36) in SQL Server
        var guidConverter = new Microsoft.EntityFrameworkCore.Storage.ValueConversion.ValueConverter<Guid, string>(
            guid => guid.ToString(),
            str => Guid.Parse(str));

        // Configure Guid properties to be stored as NVARCHAR(36)
        ConfigureGuidProperty<LtGender>(modelBuilder, x => x.IdGender);
        ConfigureGuidProperty<LtCategory>(modelBuilder, x => x.IdCategory);
        ConfigureGuidProperty<LtPayment>(modelBuilder, x => x.IdPayment);
        ConfigureGuidProperty<MsUser>(modelBuilder, x => x.IdUser);
        ConfigureGuidPropertyNullable<MsUser>(modelBuilder, x => x.IdGender);
        ConfigureGuidProperty<MsUserPassword>(modelBuilder, x => x.IdUserPassword);
        ConfigureGuidProperty<MsUserPassword>(modelBuilder, x => x.IdUser);
        ConfigureGuidProperty<MsUserSeller>(modelBuilder, x => x.IdUserSeller);
        ConfigureGuidProperty<MsUserSeller>(modelBuilder, x => x.IdUser);
        ConfigureGuidProperty<MsProduct>(modelBuilder, x => x.IdProduct);
        ConfigureGuidProperty<MsProduct>(modelBuilder, x => x.IdCategory);
        ConfigureGuidProperty<MsProduct>(modelBuilder, x => x.IdUserSeller);
        ConfigureGuidProperty<TrProductImages>(modelBuilder, x => x.IdProductImage);
        ConfigureGuidProperty<TrProductImages>(modelBuilder, x => x.IdProduct);
        ConfigureGuidProperty<TrHomeAddress>(modelBuilder, x => x.IdHomeAddress);
        ConfigureGuidProperty<TrHomeAddress>(modelBuilder, x => x.IdUser);
        ConfigureGuidProperty<TrBuyerCart>(modelBuilder, x => x.IdCart);
        ConfigureGuidProperty<TrBuyerCart>(modelBuilder, x => x.IdUser);
        ConfigureGuidProperty<TrBuyerCart>(modelBuilder, x => x.IdProduct);
        ConfigureGuidProperty<TrBuyerTransaction>(modelBuilder, x => x.IdTransaction);
        ConfigureGuidProperty<TrBuyerTransaction>(modelBuilder, x => x.IdUser);
        ConfigureGuidPropertyNullable<TrBuyerTransaction>(modelBuilder, x => x.IdHomeAddress);
        ConfigureGuidProperty<TrBuyerTransaction>(modelBuilder, x => x.IdPayment);
        ConfigureGuidProperty<TrBuyerTransactionDetail>(modelBuilder, x => x.IdTransactionDetail);
        ConfigureGuidProperty<TrBuyerTransactionDetail>(modelBuilder, x => x.IdTransaction);
        ConfigureGuidProperty<TrBuyerTransactionDetail>(modelBuilder, x => x.IdProduct);
        ConfigureGuidProperty<TrProductReview>(modelBuilder, x => x.IdReview);
        ConfigureGuidProperty<TrProductReview>(modelBuilder, x => x.IdUser);
        ConfigureGuidProperty<TrProductReview>(modelBuilder, x => x.IdProduct);
        ConfigureGuidProperty<TrProductReview>(modelBuilder, x => x.IdTransactionDetail);
    }

    private void ConfigureGuidProperty<TEntity>(ModelBuilder modelBuilder, System.Linq.Expressions.Expression<Func<TEntity, Guid>> propertyExpression)
        where TEntity : class
    {
        modelBuilder.Entity<TEntity>()
            .Property(propertyExpression)
            .HasColumnType("NVARCHAR(36)")
            .HasConversion(
                guid => guid.ToString(),
                str => Guid.Parse(str));
    }

    private void ConfigureGuidPropertyNullable<TEntity>(ModelBuilder modelBuilder, System.Linq.Expressions.Expression<Func<TEntity, Guid?>> propertyExpression)
        where TEntity : class
    {
        modelBuilder.Entity<TEntity>()
            .Property(propertyExpression)
            .HasColumnType("NVARCHAR(36)")
            .HasConversion(
                guid => guid.HasValue ? guid.Value.ToString() : null!,
                str => string.IsNullOrEmpty(str) ? (Guid?)null : Guid.Parse(str));
    }

    private void ConfigureRelationships(ModelBuilder modelBuilder)
    {
        // MsUser relationships
        modelBuilder.Entity<MsUser>()
            .HasOne(u => u.UserPassword)
            .WithOne(p => p.User)
            .HasForeignKey<MsUserPassword>(p => p.IdUser)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<MsUser>()
            .HasOne(u => u.UserSeller)
            .WithOne(s => s.User)
            .HasForeignKey<MsUserSeller>(s => s.IdUser)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<MsUser>()
            .HasMany(u => u.HomeAddresses)
            .WithOne(a => a.User)
            .HasForeignKey(a => a.IdUser)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<MsUser>()
            .HasMany(u => u.Carts)
            .WithOne(c => c.User)
            .HasForeignKey(c => c.IdUser)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<MsUser>()
            .HasMany(u => u.Transactions)
            .WithOne(t => t.User)
            .HasForeignKey(t => t.IdUser)
            .OnDelete(DeleteBehavior.Restrict);

        // Gender relationship
        modelBuilder.Entity<MsUser>()
            .HasOne(u => u.Gender)
            .WithMany()
            .HasForeignKey(u => u.IdGender)
            .OnDelete(DeleteBehavior.SetNull);

        // MsUserSeller relationships
        modelBuilder.Entity<MsUserSeller>()
            .HasMany(s => s.Products)
            .WithOne(p => p.UserSeller)
            .HasForeignKey(p => p.IdUserSeller)
            .OnDelete(DeleteBehavior.Restrict);

        // MsProduct relationships
        modelBuilder.Entity<MsProduct>()
            .HasOne(p => p.Category)
            .WithMany(c => c.Products)
            .HasForeignKey(p => p.IdCategory)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<MsProduct>()
            .HasMany(p => p.ProductImages)
            .WithOne(i => i.Product)
            .HasForeignKey(i => i.IdProduct)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<MsProduct>()
            .HasMany(p => p.Carts)
            .WithOne(c => c.Product)
            .HasForeignKey(c => c.IdProduct)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<MsProduct>()
            .HasMany(p => p.TransactionDetails)
            .WithOne(d => d.Product)
            .HasForeignKey(d => d.IdProduct)
            .OnDelete(DeleteBehavior.Restrict);

        // TrBuyerTransaction relationships
        modelBuilder.Entity<TrBuyerTransaction>()
            .HasOne(t => t.HomeAddress)
            .WithMany()
            .HasForeignKey(t => t.IdHomeAddress)
            .OnDelete(DeleteBehavior.SetNull);

        modelBuilder.Entity<TrBuyerTransaction>()
            .HasOne(t => t.Payment)
            .WithMany(p => p.Transactions)
            .HasForeignKey(t => t.IdPayment)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<TrBuyerTransaction>()
            .HasMany(t => t.TransactionDetails)
            .WithOne(d => d.Transaction)
            .HasForeignKey(d => d.IdTransaction)
            .OnDelete(DeleteBehavior.Cascade);

        // TrProductReview relationships
        modelBuilder.Entity<TrProductReview>()
            .HasOne(r => r.User)
            .WithMany()
            .HasForeignKey(r => r.IdUser)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<TrProductReview>()
            .HasOne(r => r.Product)
            .WithMany()
            .HasForeignKey(r => r.IdProduct)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<TrProductReview>()
            .HasOne(r => r.TransactionDetail)
            .WithMany()
            .HasForeignKey(r => r.IdTransactionDetail)
            .OnDelete(DeleteBehavior.Restrict);
    }

    private void ConfigureIndexes(ModelBuilder modelBuilder)
    {
        // Unique indexes
        modelBuilder.Entity<MsUser>()
            .HasIndex(u => u.Email)
            .IsUnique()
            .HasDatabaseName("IX_MsUser_Email_Unique");

        modelBuilder.Entity<MsUser>()
            .HasIndex(u => u.Username)
            .IsUnique()
            .HasDatabaseName("IX_MsUser_Username_Unique");

        modelBuilder.Entity<MsUserSeller>()
            .HasIndex(s => s.SellerCode)
            .IsUnique()
            .HasDatabaseName("IX_MsUserSeller_SellerCode_Unique");

        modelBuilder.Entity<TrBuyerTransaction>()
            .HasIndex(t => t.TransactionNumber)
            .IsUnique()
            .HasDatabaseName("IX_TrBuyerTransaction_TransactionNumber_Unique");

        // Performance indexes
        modelBuilder.Entity<MsProduct>()
            .HasIndex(p => p.IdUserSeller)
            .HasDatabaseName("IX_MsProduct_IdUserSeller");

        modelBuilder.Entity<MsProduct>()
            .HasIndex(p => p.IdCategory)
            .HasDatabaseName("IX_MsProduct_IdCategory");

        modelBuilder.Entity<MsProduct>()
            .HasIndex(p => p.IsActive)
            .HasDatabaseName("IX_MsProduct_IsActive");

        modelBuilder.Entity<TrBuyerCart>()
            .HasIndex(c => new { c.IdUser, c.IdProduct })
            .IsUnique()
            .HasDatabaseName("IX_TrBuyerCart_UserProduct_Unique");

        modelBuilder.Entity<TrBuyerTransaction>()
            .HasIndex(t => t.TransactionDate)
            .HasDatabaseName("IX_TrBuyerTransaction_TransactionDate");

        modelBuilder.Entity<TrBuyerTransaction>()
            .HasIndex(t => t.IdUser)
            .HasDatabaseName("IX_TrBuyerTransaction_IdUser");

        modelBuilder.Entity<TrBuyerTransactionDetail>()
            .HasIndex(d => d.IdTransaction)
            .HasDatabaseName("IX_TrBuyerTransactionDetail_IdTransaction");

        modelBuilder.Entity<TrBuyerTransactionDetail>()
            .HasIndex(d => d.IdProduct)
            .HasDatabaseName("IX_TrBuyerTransactionDetail_IdProduct");
    }

    private void SeedData(ModelBuilder modelBuilder)
    {
        // Seed Genders
        var maleGenderId = Guid.Parse("11111111-1111-1111-1111-111111111111");
        var femaleGenderId = Guid.Parse("22222222-2222-2222-2222-222222222222");

        modelBuilder.Entity<LtGender>().HasData(
            new LtGender { IdGender = maleGenderId, GenderName = "Laki-laki", IsActive = true },
            new LtGender { IdGender = femaleGenderId, GenderName = "Perempuan", IsActive = true }
        );

        // Seed Categories (example categories)
        var cat1 = Guid.Parse("AAAAAAAA-AAAA-AAAA-AAAA-AAAAAAAAAAAA");
        var cat2 = Guid.Parse("BBBBBBBB-BBBB-BBBB-BBBB-BBBBBBBBBBBB");
        var cat3 = Guid.Parse("CCCCCCCC-CCCC-CCCC-CCCC-CCCCCCCCCCCC");
        var cat4 = Guid.Parse("DDDDDDDD-DDDD-DDDD-DDDD-DDDDDDDDDDDD");
        var cat5 = Guid.Parse("EEEEEEEE-EEEE-EEEE-EEEE-EEEEEEEEEEEE");

        modelBuilder.Entity<LtCategory>().HasData(
            new LtCategory { IdCategory = cat1, CategoryName = "Elektronik", Description = "Produk elektronik", IsActive = true },
            new LtCategory { IdCategory = cat2, CategoryName = "Fashion", Description = "Pakaian dan aksesoris", IsActive = true },
            new LtCategory { IdCategory = cat3, CategoryName = "Makanan & Minuman", Description = "Makanan dan minuman", IsActive = true },
            new LtCategory { IdCategory = cat4, CategoryName = "Kesehatan & Kecantikan", Description = "Produk kesehatan dan kecantikan", IsActive = true },
            new LtCategory { IdCategory = cat5, CategoryName = "Rumah Tangga", Description = "Perabotan rumah tangga", IsActive = true }
        );

        // Seed Payments
        var paymentTransferId = Guid.Parse("FFFFFFFF-FFFF-FFFF-FFFF-FFFFFFFFFFFF");
        var paymentCodId = Guid.Parse("AAAAAAAA-AAAA-AAAA-AAAA-AAAAAAAAAAA1");

        modelBuilder.Entity<LtPayment>().HasData(
            new LtPayment { IdPayment = paymentTransferId, PaymentName = "Transfer Bank", Description = "Pembayaran via transfer bank", IsActive = true },
            new LtPayment { IdPayment = paymentCodId, PaymentName = "COD", Description = "Cash on Delivery - Bayar di tempat", IsActive = true }
        );
    }
}
