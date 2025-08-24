using Microsoft.EntityFrameworkCore.Migrations;

namespace InternalDatabase.Migrations
{
    public partial class addColumnTokenSerialNumber : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "TokenSerialNumber",
                table: "SendSettings",
                nullable: true);
            migrationBuilder.Sql($"UPDATE Settings SET DatabaseVersion = '{UpdatesNewVersions.Updates.TargetDatabaseVersion}'");

        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "TokenSerialNumber",
                table: "SendSettings");
        }
    }
}
