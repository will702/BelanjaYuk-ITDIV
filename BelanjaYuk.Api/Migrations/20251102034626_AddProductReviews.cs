using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BelanjaYuk.Api.Migrations
{
    /// <inheritdoc />
    public partial class AddProductReviews : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<decimal>(
                name: "DiscountPercent",
                table: "TrBuyerTransactionDetail",
                type: "decimal(5,2)",
                precision: 5,
                scale: 2,
                nullable: true,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,2)",
                oldNullable: true);

            migrationBuilder.AlterColumn<decimal>(
                name: "Rating",
                table: "MsProduct",
                type: "decimal(3,1)",
                precision: 3,
                scale: 1,
                nullable: true,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,2)",
                oldNullable: true);

            migrationBuilder.AlterColumn<decimal>(
                name: "DiscountPercent",
                table: "MsProduct",
                type: "decimal(5,2)",
                precision: 5,
                scale: 2,
                nullable: true,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,2)",
                oldNullable: true);

            migrationBuilder.CreateTable(
                name: "TrProductReview",
                columns: table => new
                {
                    IdReview = table.Column<string>(type: "NVARCHAR(36)", nullable: false),
                    IdUser = table.Column<string>(type: "NVARCHAR(36)", nullable: false),
                    IdProduct = table.Column<string>(type: "NVARCHAR(36)", nullable: false),
                    IdTransactionDetail = table.Column<string>(type: "NVARCHAR(36)", nullable: false),
                    Rating = table.Column<int>(type: "int", nullable: false),
                    Comment = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    MsProductIdProduct = table.Column<string>(type: "NVARCHAR(36)", nullable: true),
                    MsUserIdUser = table.Column<string>(type: "NVARCHAR(36)", nullable: true),
                    TrBuyerTransactionDetailIdTransactionDetail = table.Column<string>(type: "NVARCHAR(36)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TrProductReview", x => x.IdReview);
                    table.ForeignKey(
                        name: "FK_TrProductReview_MsProduct_IdProduct",
                        column: x => x.IdProduct,
                        principalTable: "MsProduct",
                        principalColumn: "IdProduct",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_TrProductReview_MsProduct_MsProductIdProduct",
                        column: x => x.MsProductIdProduct,
                        principalTable: "MsProduct",
                        principalColumn: "IdProduct");
                    table.ForeignKey(
                        name: "FK_TrProductReview_MsUser_IdUser",
                        column: x => x.IdUser,
                        principalTable: "MsUser",
                        principalColumn: "IdUser",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_TrProductReview_MsUser_MsUserIdUser",
                        column: x => x.MsUserIdUser,
                        principalTable: "MsUser",
                        principalColumn: "IdUser");
                    table.ForeignKey(
                        name: "FK_TrProductReview_TrBuyerTransactionDetail_IdTransactionDetail",
                        column: x => x.IdTransactionDetail,
                        principalTable: "TrBuyerTransactionDetail",
                        principalColumn: "IdTransactionDetail",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_TrProductReview_TrBuyerTransactionDetail_TrBuyerTransactionDetailIdTransactionDetail",
                        column: x => x.TrBuyerTransactionDetailIdTransactionDetail,
                        principalTable: "TrBuyerTransactionDetail",
                        principalColumn: "IdTransactionDetail");
                });

            migrationBuilder.CreateIndex(
                name: "IX_TrProductReview_IdProduct",
                table: "TrProductReview",
                column: "IdProduct");

            migrationBuilder.CreateIndex(
                name: "IX_TrProductReview_IdTransactionDetail",
                table: "TrProductReview",
                column: "IdTransactionDetail");

            migrationBuilder.CreateIndex(
                name: "IX_TrProductReview_IdUser",
                table: "TrProductReview",
                column: "IdUser");

            migrationBuilder.CreateIndex(
                name: "IX_TrProductReview_MsProductIdProduct",
                table: "TrProductReview",
                column: "MsProductIdProduct");

            migrationBuilder.CreateIndex(
                name: "IX_TrProductReview_MsUserIdUser",
                table: "TrProductReview",
                column: "MsUserIdUser");

            migrationBuilder.CreateIndex(
                name: "IX_TrProductReview_TrBuyerTransactionDetailIdTransactionDetail",
                table: "TrProductReview",
                column: "TrBuyerTransactionDetailIdTransactionDetail");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "TrProductReview");

            migrationBuilder.AlterColumn<decimal>(
                name: "DiscountPercent",
                table: "TrBuyerTransactionDetail",
                type: "decimal(18,2)",
                nullable: true,
                oldClrType: typeof(decimal),
                oldType: "decimal(5,2)",
                oldPrecision: 5,
                oldScale: 2,
                oldNullable: true);

            migrationBuilder.AlterColumn<decimal>(
                name: "Rating",
                table: "MsProduct",
                type: "decimal(18,2)",
                nullable: true,
                oldClrType: typeof(decimal),
                oldType: "decimal(3,1)",
                oldPrecision: 3,
                oldScale: 1,
                oldNullable: true);

            migrationBuilder.AlterColumn<decimal>(
                name: "DiscountPercent",
                table: "MsProduct",
                type: "decimal(18,2)",
                nullable: true,
                oldClrType: typeof(decimal),
                oldType: "decimal(5,2)",
                oldPrecision: 5,
                oldScale: 2,
                oldNullable: true);
        }
    }
}
