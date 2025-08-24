using Microsoft.EntityFrameworkCore.Migrations;

namespace InternalDatabase.Migrations
{
    public partial class addColumnMaximumCustomerPerson : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<decimal>(
                name: "MaximumCustomerPerson",
                table: "SendSettings",
                nullable: false,
                defaultValue: 50000m);
            migrationBuilder.Sql($"UPDATE Settings SET DatabaseVersion = '{UpdatesNewVersions.Updates.TargetDatabaseVersion}'");

        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "MaximumCustomerPerson",
                table: "SendSettings");
        }
    }
}
