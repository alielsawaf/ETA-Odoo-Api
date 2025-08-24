using Microsoft.EntityFrameworkCore.Migrations;

namespace InternalDatabase.Migrations
{
    public partial class addColumnsDelivery : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Approach",
                table: "Orders",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CountryOfOrigin",
                table: "Orders",
                nullable: false,
                 defaultValue: "EG");

            migrationBuilder.AddColumn<string>(
                name: "DateValidity",
                table: "Orders",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "DeliveryTerms",
                table: "Orders",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ExportPort",
                table: "Orders",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "GrossWeight",
                table: "Orders",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "NetWeight",
                table: "Orders",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<string>(
                name: "Packaging",
                table: "Orders",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ProformaInvoiceNumber",
                table: "Orders",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Approach",
                table: "Orders");

            migrationBuilder.DropColumn(
                name: "CountryOfOrigin",
                table: "Orders");

            migrationBuilder.DropColumn(
                name: "DateValidity",
                table: "Orders");

            migrationBuilder.DropColumn(
                name: "DeliveryTerms",
                table: "Orders");

            migrationBuilder.DropColumn(
                name: "ExportPort",
                table: "Orders");

            migrationBuilder.DropColumn(
                name: "GrossWeight",
                table: "Orders");

            migrationBuilder.DropColumn(
                name: "NetWeight",
                table: "Orders");

            migrationBuilder.DropColumn(
                name: "Packaging",
                table: "Orders");

            migrationBuilder.DropColumn(
                name: "ProformaInvoiceNumber",
                table: "Orders");
        }
    }
}
