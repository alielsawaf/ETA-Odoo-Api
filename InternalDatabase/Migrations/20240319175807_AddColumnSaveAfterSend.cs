using Microsoft.EntityFrameworkCore.Migrations;

namespace InternalDatabase.Migrations
{
    public partial class AddColumnSaveAfterSend : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "SaveAfterSend",
                table: "SendSettings",
                nullable: false,
                defaultValue: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "SaveAfterSend",
                table: "SendSettings");
        }
    }
}
