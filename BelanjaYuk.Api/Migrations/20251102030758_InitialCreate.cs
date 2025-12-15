using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace BelanjaYuk.Api.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "LtCategory",
                columns: table => new
                {
                    IdCategory = table.Column<string>(type: "NVARCHAR(36)", nullable: false),
                    CategoryName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LtCategory", x => x.IdCategory);
                });

            migrationBuilder.CreateTable(
                name: "LtGender",
                columns: table => new
                {
                    IdGender = table.Column<string>(type: "NVARCHAR(36)", nullable: false),
                    GenderName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LtGender", x => x.IdGender);
                });

            migrationBuilder.CreateTable(
                name: "LtPayment",
                columns: table => new
                {
                    IdPayment = table.Column<string>(type: "NVARCHAR(36)", nullable: false),
                    PaymentName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LtPayment", x => x.IdPayment);
                });

            migrationBuilder.CreateTable(
                name: "MsUser",
                columns: table => new
                {
                    IdUser = table.Column<string>(type: "NVARCHAR(36)", nullable: false),
                    Username = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Email = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    PhoneNumber = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    FullName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    DateOfBirth = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IdGender = table.Column<string>(type: "NVARCHAR(36)", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MsUser", x => x.IdUser);
                    table.ForeignKey(
                        name: "FK_MsUser_LtGender_IdGender",
                        column: x => x.IdGender,
                        principalTable: "LtGender",
                        principalColumn: "IdGender",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.CreateTable(
                name: "MsUserPassword",
                columns: table => new
                {
                    IdUserPassword = table.Column<string>(type: "NVARCHAR(36)", nullable: false),
                    IdUser = table.Column<string>(type: "NVARCHAR(36)", nullable: false),
                    PasswordHash = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MsUserPassword", x => x.IdUserPassword);
                    table.ForeignKey(
                        name: "FK_MsUserPassword_MsUser_IdUser",
                        column: x => x.IdUser,
                        principalTable: "MsUser",
                        principalColumn: "IdUser",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "MsUserSeller",
                columns: table => new
                {
                    IdUserSeller = table.Column<string>(type: "NVARCHAR(36)", nullable: false),
                    IdUser = table.Column<string>(type: "NVARCHAR(36)", nullable: false),
                    SellerCode = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    SellerName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    SellerUrl = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PhoneNumber = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Address = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MsUserSeller", x => x.IdUserSeller);
                    table.ForeignKey(
                        name: "FK_MsUserSeller_MsUser_IdUser",
                        column: x => x.IdUser,
                        principalTable: "MsUser",
                        principalColumn: "IdUser",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "TrHomeAddress",
                columns: table => new
                {
                    IdHomeAddress = table.Column<string>(type: "NVARCHAR(36)", nullable: false),
                    IdUser = table.Column<string>(type: "NVARCHAR(36)", nullable: false),
                    AddressLine1 = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    AddressLine2 = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    City = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Province = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    PostalCode = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    RecipientName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    RecipientPhone = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsDefault = table.Column<bool>(type: "bit", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TrHomeAddress", x => x.IdHomeAddress);
                    table.ForeignKey(
                        name: "FK_TrHomeAddress_MsUser_IdUser",
                        column: x => x.IdUser,
                        principalTable: "MsUser",
                        principalColumn: "IdUser",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "MsProduct",
                columns: table => new
                {
                    IdProduct = table.Column<string>(type: "NVARCHAR(36)", nullable: false),
                    IdCategory = table.Column<string>(type: "NVARCHAR(36)", nullable: false),
                    IdUserSeller = table.Column<string>(type: "NVARCHAR(36)", nullable: false),
                    ProductName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Price = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    DiscountPercent = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    DiscountAmount = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    Stock = table.Column<int>(type: "int", nullable: false),
                    Rating = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    ReviewCount = table.Column<int>(type: "int", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    DateIn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MsProduct", x => x.IdProduct);
                    table.ForeignKey(
                        name: "FK_MsProduct_LtCategory_IdCategory",
                        column: x => x.IdCategory,
                        principalTable: "LtCategory",
                        principalColumn: "IdCategory",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_MsProduct_MsUserSeller_IdUserSeller",
                        column: x => x.IdUserSeller,
                        principalTable: "MsUserSeller",
                        principalColumn: "IdUserSeller",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "TrBuyerTransaction",
                columns: table => new
                {
                    IdTransaction = table.Column<string>(type: "NVARCHAR(36)", nullable: false),
                    IdUser = table.Column<string>(type: "NVARCHAR(36)", nullable: false),
                    IdHomeAddress = table.Column<string>(type: "NVARCHAR(36)", nullable: true),
                    IdPayment = table.Column<string>(type: "NVARCHAR(36)", nullable: false),
                    TransactionNumber = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    TransactionDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    TotalAmount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Status = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Notes = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TrBuyerTransaction", x => x.IdTransaction);
                    table.ForeignKey(
                        name: "FK_TrBuyerTransaction_LtPayment_IdPayment",
                        column: x => x.IdPayment,
                        principalTable: "LtPayment",
                        principalColumn: "IdPayment",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_TrBuyerTransaction_MsUser_IdUser",
                        column: x => x.IdUser,
                        principalTable: "MsUser",
                        principalColumn: "IdUser",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_TrBuyerTransaction_TrHomeAddress_IdHomeAddress",
                        column: x => x.IdHomeAddress,
                        principalTable: "TrHomeAddress",
                        principalColumn: "IdHomeAddress",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.CreateTable(
                name: "TrBuyerCart",
                columns: table => new
                {
                    IdCart = table.Column<string>(type: "NVARCHAR(36)", nullable: false),
                    IdUser = table.Column<string>(type: "NVARCHAR(36)", nullable: false),
                    IdProduct = table.Column<string>(type: "NVARCHAR(36)", nullable: false),
                    Quantity = table.Column<int>(type: "int", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TrBuyerCart", x => x.IdCart);
                    table.ForeignKey(
                        name: "FK_TrBuyerCart_MsProduct_IdProduct",
                        column: x => x.IdProduct,
                        principalTable: "MsProduct",
                        principalColumn: "IdProduct",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_TrBuyerCart_MsUser_IdUser",
                        column: x => x.IdUser,
                        principalTable: "MsUser",
                        principalColumn: "IdUser",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "TrProductImages",
                columns: table => new
                {
                    IdProductImage = table.Column<string>(type: "NVARCHAR(36)", nullable: false),
                    IdProduct = table.Column<string>(type: "NVARCHAR(36)", nullable: false),
                    ImageUrl = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ImageName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DisplayOrder = table.Column<int>(type: "int", nullable: true),
                    IsPrimary = table.Column<bool>(type: "bit", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TrProductImages", x => x.IdProductImage);
                    table.ForeignKey(
                        name: "FK_TrProductImages_MsProduct_IdProduct",
                        column: x => x.IdProduct,
                        principalTable: "MsProduct",
                        principalColumn: "IdProduct",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "TrBuyerTransactionDetail",
                columns: table => new
                {
                    IdTransactionDetail = table.Column<string>(type: "NVARCHAR(36)", nullable: false),
                    IdTransaction = table.Column<string>(type: "NVARCHAR(36)", nullable: false),
                    IdProduct = table.Column<string>(type: "NVARCHAR(36)", nullable: false),
                    Qty = table.Column<int>(type: "int", nullable: false),
                    Price = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    DiscountPercent = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    DiscountAmount = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    FinalPrice = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TrBuyerTransactionDetail", x => x.IdTransactionDetail);
                    table.ForeignKey(
                        name: "FK_TrBuyerTransactionDetail_MsProduct_IdProduct",
                        column: x => x.IdProduct,
                        principalTable: "MsProduct",
                        principalColumn: "IdProduct",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_TrBuyerTransactionDetail_TrBuyerTransaction_IdTransaction",
                        column: x => x.IdTransaction,
                        principalTable: "TrBuyerTransaction",
                        principalColumn: "IdTransaction",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "LtCategory",
                columns: new[] { "IdCategory", "CategoryName", "Description", "IsActive" },
                values: new object[,]
                {
                    { "aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa", "Elektronik", "Produk elektronik", true },
                    { "bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb", "Fashion", "Pakaian dan aksesoris", true },
                    { "cccccccc-cccc-cccc-cccc-cccccccccccc", "Makanan & Minuman", "Makanan dan minuman", true },
                    { "dddddddd-dddd-dddd-dddd-dddddddddddd", "Kesehatan & Kecantikan", "Produk kesehatan dan kecantikan", true },
                    { "eeeeeeee-eeee-eeee-eeee-eeeeeeeeeeee", "Rumah Tangga", "Perabotan rumah tangga", true }
                });

            migrationBuilder.InsertData(
                table: "LtGender",
                columns: new[] { "IdGender", "GenderName", "IsActive" },
                values: new object[,]
                {
                    { "11111111-1111-1111-1111-111111111111", "Laki-laki", true },
                    { "22222222-2222-2222-2222-222222222222", "Perempuan", true }
                });

            migrationBuilder.InsertData(
                table: "LtPayment",
                columns: new[] { "IdPayment", "Description", "IsActive", "PaymentName" },
                values: new object[,]
                {
                    { "aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaa1", "Cash on Delivery - Bayar di tempat", true, "COD" },
                    { "ffffffff-ffff-ffff-ffff-ffffffffffff", "Pembayaran via transfer bank", true, "Transfer Bank" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_MsProduct_IdCategory",
                table: "MsProduct",
                column: "IdCategory");

            migrationBuilder.CreateIndex(
                name: "IX_MsProduct_IdUserSeller",
                table: "MsProduct",
                column: "IdUserSeller");

            migrationBuilder.CreateIndex(
                name: "IX_MsProduct_IsActive",
                table: "MsProduct",
                column: "IsActive");

            migrationBuilder.CreateIndex(
                name: "IX_MsUser_Email_Unique",
                table: "MsUser",
                column: "Email",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_MsUser_IdGender",
                table: "MsUser",
                column: "IdGender");

            migrationBuilder.CreateIndex(
                name: "IX_MsUser_Username_Unique",
                table: "MsUser",
                column: "Username",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_MsUserPassword_IdUser",
                table: "MsUserPassword",
                column: "IdUser",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_MsUserSeller_IdUser",
                table: "MsUserSeller",
                column: "IdUser",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_MsUserSeller_SellerCode_Unique",
                table: "MsUserSeller",
                column: "SellerCode",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_TrBuyerCart_IdProduct",
                table: "TrBuyerCart",
                column: "IdProduct");

            migrationBuilder.CreateIndex(
                name: "IX_TrBuyerCart_UserProduct_Unique",
                table: "TrBuyerCart",
                columns: new[] { "IdUser", "IdProduct" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_TrBuyerTransaction_IdHomeAddress",
                table: "TrBuyerTransaction",
                column: "IdHomeAddress");

            migrationBuilder.CreateIndex(
                name: "IX_TrBuyerTransaction_IdPayment",
                table: "TrBuyerTransaction",
                column: "IdPayment");

            migrationBuilder.CreateIndex(
                name: "IX_TrBuyerTransaction_IdUser",
                table: "TrBuyerTransaction",
                column: "IdUser");

            migrationBuilder.CreateIndex(
                name: "IX_TrBuyerTransaction_TransactionDate",
                table: "TrBuyerTransaction",
                column: "TransactionDate");

            migrationBuilder.CreateIndex(
                name: "IX_TrBuyerTransaction_TransactionNumber_Unique",
                table: "TrBuyerTransaction",
                column: "TransactionNumber",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_TrBuyerTransactionDetail_IdProduct",
                table: "TrBuyerTransactionDetail",
                column: "IdProduct");

            migrationBuilder.CreateIndex(
                name: "IX_TrBuyerTransactionDetail_IdTransaction",
                table: "TrBuyerTransactionDetail",
                column: "IdTransaction");

            migrationBuilder.CreateIndex(
                name: "IX_TrHomeAddress_IdUser",
                table: "TrHomeAddress",
                column: "IdUser");

            migrationBuilder.CreateIndex(
                name: "IX_TrProductImages_IdProduct",
                table: "TrProductImages",
                column: "IdProduct");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "MsUserPassword");

            migrationBuilder.DropTable(
                name: "TrBuyerCart");

            migrationBuilder.DropTable(
                name: "TrBuyerTransactionDetail");

            migrationBuilder.DropTable(
                name: "TrProductImages");

            migrationBuilder.DropTable(
                name: "TrBuyerTransaction");

            migrationBuilder.DropTable(
                name: "MsProduct");

            migrationBuilder.DropTable(
                name: "LtPayment");

            migrationBuilder.DropTable(
                name: "TrHomeAddress");

            migrationBuilder.DropTable(
                name: "LtCategory");

            migrationBuilder.DropTable(
                name: "MsUserSeller");

            migrationBuilder.DropTable(
                name: "MsUser");

            migrationBuilder.DropTable(
                name: "LtGender");
        }
    }
}
