using Microsoft.EntityFrameworkCore.Migrations;

namespace InternalDatabase.Migrations
{
    public partial class addColumnShowResultAfterSendAnd : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "ShowResultAfterSend",
                table: "SendSettings",
                nullable: false,
                defaultValue: true);
            migrationBuilder.Sql($"UPDATE Settings SET DatabaseVersion = '{UpdatesNewVersions.Updates.TargetDatabaseVersion}'");

        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ShowResultAfterSend",
                table: "SendSettings");
        }
    }
}
