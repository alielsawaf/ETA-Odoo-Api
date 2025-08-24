using Microsoft.EntityFrameworkCore.Migrations;

namespace InternalDatabase.Migrations
{
    public partial class addBuildingNumberForBranch : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "BuildingNumber",
                table: "Branches",
                nullable: true);
            migrationBuilder.Sql($"UPDATE Settings SET DatabaseVersion = '{UpdatesNewVersions.Updates.TargetDatabaseVersion}'");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "BuildingNumber",
                table: "Branches");
        }
    }
}
