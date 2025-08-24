using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace InternalDatabase.Migrations
{
    public partial class initilDB : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Branches",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    RowStatus = table.Column<int>(nullable: false),
                    RegistrationTaxFlag = table.Column<string>(nullable: true),
                    UserId = table.Column<int>(nullable: true),
                    Name = table.Column<string>(nullable: true),
                    TaxNumber = table.Column<string>(nullable: true),
                    RegistrationNumber = table.Column<string>(nullable: true),
                    Address = table.Column<string>(nullable: true),
                    BranchID = table.Column<string>(nullable: true),
                    Governate = table.Column<string>(nullable: true),
                    RegionCity = table.Column<string>(nullable: true),
                    Street = table.Column<string>(nullable: true),
                    Phone1 = table.Column<string>(nullable: true),
                    Phone2 = table.Column<string>(nullable: true),
                    Phone3 = table.Column<string>(nullable: true),
                    Fax = table.Column<string>(nullable: true),
                    Email = table.Column<string>(nullable: true),
                    BankName = table.Column<string>(nullable: true),
                    AccountNo = table.Column<string>(nullable: true),
                    IBANNumber = table.Column<string>(nullable: true),
                    BankAddress = table.Column<string>(nullable: true),
                    Active = table.Column<bool>(nullable: false),
                    Logo = table.Column<byte[]>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Branches", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Customers",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    RowStatus = table.Column<int>(nullable: false),
                    RegistrationTaxFlag = table.Column<string>(nullable: true),
                    UserId = table.Column<int>(nullable: true),
                    InternalId = table.Column<string>(nullable: true),
                    Name = table.Column<string>(nullable: true),
                    Phone = table.Column<string>(nullable: true),
                    Email = table.Column<string>(nullable: true),
                    RegistrationNumber = table.Column<string>(nullable: true),
                    CustomerType = table.Column<int>(nullable: false),
                    Country = table.Column<string>(nullable: true),
                    Governate = table.Column<string>(nullable: true),
                    RegionCity = table.Column<string>(nullable: true),
                    Street = table.Column<string>(nullable: true),
                    BuildingNumber = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Customers", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Products",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    RowStatus = table.Column<int>(nullable: false),
                    RegistrationTaxFlag = table.Column<string>(nullable: true),
                    UserId = table.Column<int>(nullable: true),
                    InternalId = table.Column<string>(nullable: true),
                    Name = table.Column<string>(nullable: true),
                    Price = table.Column<decimal>(nullable: false),
                    Barcode = table.Column<string>(nullable: true),
                    DescaraptionEnglish = table.Column<string>(nullable: true),
                    ItemCode = table.Column<string>(nullable: true),
                    UnitCode = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Products", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "SendSettings",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    RowStatus = table.Column<int>(nullable: false),
                    RegistrationTaxFlag = table.Column<string>(nullable: true),
                    UserId = table.Column<int>(nullable: true),
                    AutoSendExcel = table.Column<bool>(nullable: false),
                    FoledPathExcel = table.Column<string>(nullable: true),
                    AutoSendERP = table.Column<bool>(nullable: false),
                    AutoSendType = table.Column<int>(nullable: false),
                    EachTimeForSendERP = table.Column<int>(nullable: false),
                    TokenSignatureType = table.Column<int>(nullable: false),
                    CountOfSendOneRequst = table.Column<int>(nullable: false),
                    InvoiceId = table.Column<string>(nullable: true),
                    Customer = table.Column<string>(nullable: true),
                    CustomerFixed = table.Column<bool>(nullable: false),
                    CustomerTaxRegistration = table.Column<string>(nullable: true),
                    CustomerTaxRegistrationFixed = table.Column<bool>(nullable: false),
                    Date = table.Column<string>(nullable: true),
                    Currency = table.Column<string>(nullable: true),
                    CurrencyFixed = table.Column<bool>(nullable: false),
                    ExchangeRate = table.Column<string>(nullable: true),
                    ExchangeRateFixed = table.Column<bool>(nullable: false),
                    ItemName = table.Column<string>(nullable: true),
                    ItemNameFixed = table.Column<bool>(nullable: false),
                    ItemCode = table.Column<string>(nullable: true),
                    ItemCodeFixed = table.Column<bool>(nullable: false),
                    Qty = table.Column<string>(nullable: true),
                    QtyFixed = table.Column<bool>(nullable: false),
                    SalesPrice = table.Column<string>(nullable: true),
                    SalesPriceFixed = table.Column<bool>(nullable: false),
                    ExtraInvoiceDiscount = table.Column<string>(nullable: true),
                    ExtraInvoiceDiscountFixed = table.Column<bool>(nullable: false),
                    DiscountPercent = table.Column<string>(nullable: true),
                    DiscountPercentFixed = table.Column<bool>(nullable: false),
                    DiscountAmount = table.Column<string>(nullable: true),
                    DiscountAmountFixed = table.Column<bool>(nullable: false),
                    PaymentMethod = table.Column<string>(nullable: true),
                    PaymentMethodFixed = table.Column<bool>(nullable: false),
                    T1 = table.Column<string>(nullable: true),
                    T1Fixed = table.Column<bool>(nullable: false),
                    T2 = table.Column<string>(nullable: true),
                    T2Fixed = table.Column<bool>(nullable: false),
                    T4 = table.Column<string>(nullable: true),
                    T4Fixed = table.Column<bool>(nullable: false),
                    T5 = table.Column<string>(nullable: true),
                    T5Fixed = table.Column<bool>(nullable: false),
                    T6 = table.Column<string>(nullable: true),
                    T6Fixed = table.Column<bool>(nullable: false),
                    T8 = table.Column<string>(nullable: true),
                    T8Fixed = table.Column<bool>(nullable: false),
                    T4SubType = table.Column<string>(nullable: true),
                    T4SubTypeFixed = table.Column<bool>(nullable: false),
                    InvoiceType = table.Column<string>(nullable: true),
                    InvoiceTypeFixed = table.Column<bool>(nullable: false),
                    ItemId = table.Column<string>(nullable: true),
                    ItemIdFixed = table.Column<bool>(nullable: false),
                    PurchaseOrderReference = table.Column<string>(nullable: true),
                    PurchaseOrderReferenceFixed = table.Column<bool>(nullable: false),
                    PurchaseOrderDescription = table.Column<string>(nullable: true),
                    PurchaseOrderDescriptionFixed = table.Column<bool>(nullable: false),
                    SalesOrderReference = table.Column<string>(nullable: true),
                    SalesOrderReferenceFixed = table.Column<bool>(nullable: false),
                    SalesOrderDescription = table.Column<string>(nullable: true),
                    SalesOrderDescriptionFixed = table.Column<bool>(nullable: false),
                    ReferenceOldUUID = table.Column<string>(nullable: true),
                    ReferenceOldUUIDFixed = table.Column<bool>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SendSettings", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Settings",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    RowStatus = table.Column<int>(nullable: false),
                    RegistrationTaxFlag = table.Column<string>(nullable: true),
                    UserId = table.Column<int>(nullable: true),
                    ProductId = table.Column<string>(nullable: true),
                    LicenseKey = table.Column<string>(nullable: true),
                    DatabaseVersion = table.Column<string>(nullable: true),
                    CustomerConfiguration = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Settings", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Users",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    RowStatus = table.Column<int>(nullable: false),
                    RegistrationTaxFlag = table.Column<string>(nullable: true),
                    UserId = table.Column<int>(nullable: true),
                    Name = table.Column<string>(nullable: true),
                    Password = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Users", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Orders",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    RowStatus = table.Column<int>(nullable: false),
                    RegistrationTaxFlag = table.Column<string>(nullable: true),
                    UserId = table.Column<int>(nullable: true),
                    InvoiceId = table.Column<string>(nullable: true),
                    UUId = table.Column<string>(nullable: true),
                    SubmissionUUID = table.Column<string>(nullable: true),
                    Date = table.Column<DateTime>(nullable: false),
                    CreationDate = table.Column<DateTime>(nullable: false),
                    Total = table.Column<decimal>(nullable: false),
                    NetTotal = table.Column<decimal>(nullable: false),
                    TotalTax = table.Column<decimal>(nullable: false),
                    ExtraInvoiceDiscount = table.Column<decimal>(nullable: false),
                    TotalDiscount = table.Column<decimal>(nullable: false),
                    StoreId = table.Column<string>(nullable: true),
                    DateTimeIssued = table.Column<string>(nullable: true),
                    Status = table.Column<int>(nullable: false),
                    InvoiceType = table.Column<int>(nullable: false),
                    OrderType = table.Column<int>(nullable: false),
                    OrderSanded = table.Column<int>(nullable: false),
                    CustomerId = table.Column<int>(nullable: true),
                    Currency = table.Column<string>(nullable: true),
                    ExchangeRate = table.Column<decimal>(nullable: false),
                    PurchaseOrderDescription = table.Column<string>(nullable: true),
                    PurchaseOrderReference = table.Column<string>(nullable: true),
                    SalesOrderDescription = table.Column<string>(nullable: true),
                    SalesOrderReference = table.Column<string>(nullable: true),
                    PaymentMethod = table.Column<string>(nullable: true),
                    BankName = table.Column<string>(nullable: true),
                    BankAddress = table.Column<string>(nullable: true),
                    BankAccountNo = table.Column<string>(nullable: true),
                    BankAccountIBAN = table.Column<string>(nullable: true),
                    SwiftCode = table.Column<string>(nullable: true),
                    PaymentTerms = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Orders", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Orders_Customers_CustomerId",
                        column: x => x.CustomerId,
                        principalTable: "Customers",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "OrderDetails",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    RowStatus = table.Column<int>(nullable: false),
                    RegistrationTaxFlag = table.Column<string>(nullable: true),
                    UserId = table.Column<int>(nullable: true),
                    ProductId = table.Column<int>(nullable: false),
                    OrderId = table.Column<int>(nullable: false),
                    ProductName = table.Column<string>(nullable: true),
                    Qty = table.Column<decimal>(nullable: false),
                    Price = table.Column<decimal>(nullable: false),
                    DiscountPercentage = table.Column<decimal>(nullable: false),
                    DiscountAmount = table.Column<decimal>(nullable: false),
                    DiscountAfterTax = table.Column<decimal>(nullable: false),
                    Total = table.Column<decimal>(nullable: false),
                    Net = table.Column<decimal>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OrderDetails", x => x.Id);
                    table.ForeignKey(
                        name: "FK_OrderDetails_Orders_OrderId",
                        column: x => x.OrderId,
                        principalTable: "Orders",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_OrderDetails_Products_ProductId",
                        column: x => x.ProductId,
                        principalTable: "Products",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "TaxableItem",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    RowStatus = table.Column<int>(nullable: false),
                    RegistrationTaxFlag = table.Column<string>(nullable: true),
                    UserId = table.Column<int>(nullable: true),
                    taxType = table.Column<string>(nullable: true),
                    amount = table.Column<decimal>(nullable: false),
                    subType = table.Column<string>(nullable: true),
                    rate = table.Column<decimal>(nullable: false),
                    OrderDetailId = table.Column<int>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TaxableItem", x => x.Id);
                    table.ForeignKey(
                        name: "FK_TaxableItem_OrderDetails_OrderDetailId",
                        column: x => x.OrderDetailId,
                        principalTable: "OrderDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_OrderDetails_OrderId",
                table: "OrderDetails",
                column: "OrderId");

            migrationBuilder.CreateIndex(
                name: "IX_OrderDetails_ProductId",
                table: "OrderDetails",
                column: "ProductId");

            migrationBuilder.CreateIndex(
                name: "IX_Orders_CustomerId",
                table: "Orders",
                column: "CustomerId");

            migrationBuilder.CreateIndex(
                name: "IX_TaxableItem_OrderDetailId",
                table: "TaxableItem",
                column: "OrderDetailId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Branches");

            migrationBuilder.DropTable(
                name: "SendSettings");

            migrationBuilder.DropTable(
                name: "Settings");

            migrationBuilder.DropTable(
                name: "TaxableItem");

            migrationBuilder.DropTable(
                name: "Users");

            migrationBuilder.DropTable(
                name: "OrderDetails");

            migrationBuilder.DropTable(
                name: "Orders");

            migrationBuilder.DropTable(
                name: "Products");

            migrationBuilder.DropTable(
                name: "Customers");
        }
    }
}
