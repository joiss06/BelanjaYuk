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
                name: "LtCategories",
                columns: table => new
                {
                    IdCategory = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    CategoryName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    DateIn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UserIn = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DateUp = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UserUp = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LtCategories", x => x.IdCategory);
                });

            migrationBuilder.CreateTable(
                name: "LtGenders",
                columns: table => new
                {
                    IdGender = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    GenderName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    DateIn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UserIn = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DateUp = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UserUp = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LtGenders", x => x.IdGender);
                });

            migrationBuilder.CreateTable(
                name: "LtPayments",
                columns: table => new
                {
                    IdPayment = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    PaymentName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    DateIn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UserIn = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DateUp = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UserUp = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LtPayments", x => x.IdPayment);
                });

            migrationBuilder.CreateTable(
                name: "MsUsers",
                columns: table => new
                {
                    IdUser = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    UserName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Email = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    PhoneNumber = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Firstname = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    LastName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    PasswordHash = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Role = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    DOB = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IdGender = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    GenderIdGender = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    DateIn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UserIn = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DateUp = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UserUp = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MsUsers", x => x.IdUser);
                    table.ForeignKey(
                        name: "FK_MsUsers_LtGenders_GenderIdGender",
                        column: x => x.GenderIdGender,
                        principalTable: "LtGenders",
                        principalColumn: "IdGender");
                });

            migrationBuilder.CreateTable(
                name: "MsUserPasswords",
                columns: table => new
                {
                    IdUserPassword = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    IdUser = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    PasswordHash = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    DateIn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UserIn = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DateUp = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UserUp = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MsUserPasswords", x => x.IdUserPassword);
                    table.ForeignKey(
                        name: "FK_MsUserPasswords_MsUsers_IdUser",
                        column: x => x.IdUser,
                        principalTable: "MsUsers",
                        principalColumn: "IdUser",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "MsUserSellers",
                columns: table => new
                {
                    IdUserSeller = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    IdUser = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    UserIdUser = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    SellerName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    SellerDesc = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Address = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    SellerCode = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    PhoneNumber = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    DateIn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UserIn = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DateUp = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UserUp = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MsUserSellers", x => x.IdUserSeller);
                    table.ForeignKey(
                        name: "FK_MsUserSellers_MsUsers_UserIdUser",
                        column: x => x.UserIdUser,
                        principalTable: "MsUsers",
                        principalColumn: "IdUser");
                });

            migrationBuilder.CreateTable(
                name: "TrBuyerTransactions",
                columns: table => new
                {
                    IdBuyerTransaction = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    IdUser = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    UserIdUser = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    IdPayment = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    PaymentIdPayment = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    FinalPrice = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Rating = table.Column<int>(type: "int", nullable: true),
                    RatingComment = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DateIn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UserIn = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DateUp = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UserUp = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TrBuyerTransactions", x => x.IdBuyerTransaction);
                    table.ForeignKey(
                        name: "FK_TrBuyerTransactions_LtPayments_PaymentIdPayment",
                        column: x => x.PaymentIdPayment,
                        principalTable: "LtPayments",
                        principalColumn: "IdPayment");
                    table.ForeignKey(
                        name: "FK_TrBuyerTransactions_MsUsers_UserIdUser",
                        column: x => x.UserIdUser,
                        principalTable: "MsUsers",
                        principalColumn: "IdUser");
                });

            migrationBuilder.CreateTable(
                name: "TrHomeAddresses",
                columns: table => new
                {
                    IdhomeAddress = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    IdUser = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    UserIdUser = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    Provinsi = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    KotaKabupaten = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Kecamatan = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    KodePos = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    HomeAddressDesc = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    IsPrimaryAddress = table.Column<bool>(type: "bit", nullable: false),
                    DateIn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UserIn = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DateUp = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UserUp = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TrHomeAddresses", x => x.IdhomeAddress);
                    table.ForeignKey(
                        name: "FK_TrHomeAddresses_MsUsers_UserIdUser",
                        column: x => x.UserIdUser,
                        principalTable: "MsUsers",
                        principalColumn: "IdUser");
                });

            migrationBuilder.CreateTable(
                name: "MsProducts",
                columns: table => new
                {
                    IdProduct = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    IdUserSeller = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    UserSellerIdUserSeller = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    ProductName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ProductDesc = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    IdCategory = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CategoryIdCategory = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    Price = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    DiscountProduct = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Qty = table.Column<int>(type: "int", nullable: false),
                    DateIn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UserIn = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DateUp = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UserUp = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MsProducts", x => x.IdProduct);
                    table.ForeignKey(
                        name: "FK_MsProducts_LtCategories_CategoryIdCategory",
                        column: x => x.CategoryIdCategory,
                        principalTable: "LtCategories",
                        principalColumn: "IdCategory");
                    table.ForeignKey(
                        name: "FK_MsProducts_MsUserSellers_UserSellerIdUserSeller",
                        column: x => x.UserSellerIdUserSeller,
                        principalTable: "MsUserSellers",
                        principalColumn: "IdUserSeller");
                });

            migrationBuilder.CreateTable(
                name: "TrBuyerCarts",
                columns: table => new
                {
                    IdBuyerCart = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    IdProduct = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ProductIdProduct = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    IdUser = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    UserIdUser = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    Qty = table.Column<int>(type: "int", nullable: false),
                    DateIn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UserIn = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DateUp = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UserUp = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TrBuyerCarts", x => x.IdBuyerCart);
                    table.ForeignKey(
                        name: "FK_TrBuyerCarts_MsProducts_ProductIdProduct",
                        column: x => x.ProductIdProduct,
                        principalTable: "MsProducts",
                        principalColumn: "IdProduct");
                    table.ForeignKey(
                        name: "FK_TrBuyerCarts_MsUsers_UserIdUser",
                        column: x => x.UserIdUser,
                        principalTable: "MsUsers",
                        principalColumn: "IdUser");
                });

            migrationBuilder.CreateTable(
                name: "TrBuyerTransactionDetails",
                columns: table => new
                {
                    IdBuyerTransactionDetail = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    IdBuyerTransaction = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    BuyerTransactionIdBuyerTransaction = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    IdProduct = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ProductIdProduct = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    Qty = table.Column<int>(type: "int", nullable: false),
                    PriceProduct = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    DiscountProduct = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Rating = table.Column<int>(type: "int", nullable: true),
                    RatingComment = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DateIn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UserIn = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DateUp = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UserUp = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TrBuyerTransactionDetails", x => x.IdBuyerTransactionDetail);
                    table.ForeignKey(
                        name: "FK_TrBuyerTransactionDetails_MsProducts_ProductIdProduct",
                        column: x => x.ProductIdProduct,
                        principalTable: "MsProducts",
                        principalColumn: "IdProduct");
                    table.ForeignKey(
                        name: "FK_TrBuyerTransactionDetails_TrBuyerTransactions_BuyerTransactionIdBuyerTransaction",
                        column: x => x.BuyerTransactionIdBuyerTransaction,
                        principalTable: "TrBuyerTransactions",
                        principalColumn: "IdBuyerTransaction");
                });

            migrationBuilder.CreateTable(
                name: "TrProductImages",
                columns: table => new
                {
                    IdProductImages = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    IdProduct = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ProductIdProduct = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    ProductImage = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    DateIn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UserIn = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DateUp = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UserUp = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TrProductImages", x => x.IdProductImages);
                    table.ForeignKey(
                        name: "FK_TrProductImages_MsProducts_ProductIdProduct",
                        column: x => x.ProductIdProduct,
                        principalTable: "MsProducts",
                        principalColumn: "IdProduct");
                });

            migrationBuilder.InsertData(
                table: "LtGenders",
                columns: new[] { "IdGender", "DateIn", "DateUp", "GenderName", "IsActive", "UserIn", "UserUp" },
                values: new object[,]
                {
                    { "g1", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Male", true, null, null },
                    { "g2", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Female", true, null, null }
                });

            migrationBuilder.InsertData(
                table: "LtPayments",
                columns: new[] { "IdPayment", "DateIn", "DateUp", "IsActive", "PaymentName", "UserIn", "UserUp" },
                values: new object[,]
                {
                    { "p1", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, true, "Cash", null, null },
                    { "p2", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, true, "Transfer", null, null }
                });

            migrationBuilder.InsertData(
                table: "MsProducts",
                columns: new[] { "IdProduct", "CategoryIdCategory", "DateIn", "DateUp", "DiscountProduct", "IdCategory", "IdUserSeller", "IsActive", "Price", "ProductDesc", "ProductName", "Qty", "UserIn", "UserSellerIdUserSeller", "UserUp" },
                values: new object[] { "pr1", null, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 0m, "c1", "s1", true, 25000m, "Gantungan kunci lucu dari benang rajut", "Gantungan Kunci Crochet", 10, null, null, null });

            migrationBuilder.InsertData(
                table: "MsUserSellers",
                columns: new[] { "IdUserSeller", "Address", "DateIn", "DateUp", "IdUser", "IsActive", "PhoneNumber", "SellerCode", "SellerDesc", "SellerName", "UserIdUser", "UserIn", "UserUp" },
                values: new object[] { "s1", "Jakarta", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "u2", true, "08567891234", "SC001", "Menjual produk rajutan handmade", "BudiCraft", null, null, null });

            migrationBuilder.InsertData(
                table: "MsUsers",
                columns: new[] { "IdUser", "DOB", "DateIn", "DateUp", "Email", "Firstname", "GenderIdGender", "IdGender", "IsActive", "LastName", "PasswordHash", "PhoneNumber", "Role", "UserIn", "UserName", "UserUp" },
                values: new object[,]
                {
                    { "u1", null, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "joy@example.com", "Joy", null, "g2", true, "Velensia", "oQnjaUetVt4dyhzEnw74rJrZp7GqDfQfs8TLc8H/Aeo=", "08123456789", "Buyer", null, "joyvel", null },
                    { "u2", null, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "budi@example.com", "Budi", null, "g1", true, "Santoso", "oQnjaUetVt4dyhzEnw74rJrZp7GqDfQfs8TLc8H/Aeo=", "08567891234", "Seller", null, "budi123", null }
                });

            migrationBuilder.InsertData(
                table: "TrBuyerTransactions",
                columns: new[] { "IdBuyerTransaction", "DateIn", "DateUp", "FinalPrice", "IdPayment", "IdUser", "IsActive", "PaymentIdPayment", "Rating", "RatingComment", "UserIdUser", "UserIn", "UserUp" },
                values: new object[] { "t1", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 25000m, "p2", "u1", true, null, 5, "Produk bagus banget!", null, null, null });

            migrationBuilder.CreateIndex(
                name: "IX_MsProducts_CategoryIdCategory",
                table: "MsProducts",
                column: "CategoryIdCategory");

            migrationBuilder.CreateIndex(
                name: "IX_MsProducts_UserSellerIdUserSeller",
                table: "MsProducts",
                column: "UserSellerIdUserSeller");

            migrationBuilder.CreateIndex(
                name: "IX_MsUserPasswords_IdUser",
                table: "MsUserPasswords",
                column: "IdUser",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_MsUsers_GenderIdGender",
                table: "MsUsers",
                column: "GenderIdGender");

            migrationBuilder.CreateIndex(
                name: "IX_MsUserSellers_UserIdUser",
                table: "MsUserSellers",
                column: "UserIdUser");

            migrationBuilder.CreateIndex(
                name: "IX_TrBuyerCarts_ProductIdProduct",
                table: "TrBuyerCarts",
                column: "ProductIdProduct");

            migrationBuilder.CreateIndex(
                name: "IX_TrBuyerCarts_UserIdUser",
                table: "TrBuyerCarts",
                column: "UserIdUser");

            migrationBuilder.CreateIndex(
                name: "IX_TrBuyerTransactionDetails_BuyerTransactionIdBuyerTransaction",
                table: "TrBuyerTransactionDetails",
                column: "BuyerTransactionIdBuyerTransaction");

            migrationBuilder.CreateIndex(
                name: "IX_TrBuyerTransactionDetails_ProductIdProduct",
                table: "TrBuyerTransactionDetails",
                column: "ProductIdProduct");

            migrationBuilder.CreateIndex(
                name: "IX_TrBuyerTransactions_PaymentIdPayment",
                table: "TrBuyerTransactions",
                column: "PaymentIdPayment");

            migrationBuilder.CreateIndex(
                name: "IX_TrBuyerTransactions_UserIdUser",
                table: "TrBuyerTransactions",
                column: "UserIdUser");

            migrationBuilder.CreateIndex(
                name: "IX_TrHomeAddresses_UserIdUser",
                table: "TrHomeAddresses",
                column: "UserIdUser");

            migrationBuilder.CreateIndex(
                name: "IX_TrProductImages_ProductIdProduct",
                table: "TrProductImages",
                column: "ProductIdProduct");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "MsUserPasswords");

            migrationBuilder.DropTable(
                name: "TrBuyerCarts");

            migrationBuilder.DropTable(
                name: "TrBuyerTransactionDetails");

            migrationBuilder.DropTable(
                name: "TrHomeAddresses");

            migrationBuilder.DropTable(
                name: "TrProductImages");

            migrationBuilder.DropTable(
                name: "TrBuyerTransactions");

            migrationBuilder.DropTable(
                name: "MsProducts");

            migrationBuilder.DropTable(
                name: "LtPayments");

            migrationBuilder.DropTable(
                name: "LtCategories");

            migrationBuilder.DropTable(
                name: "MsUserSellers");

            migrationBuilder.DropTable(
                name: "MsUsers");

            migrationBuilder.DropTable(
                name: "LtGenders");
        }
    }
}
