using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace WebBackend_2024_Med_System.Migrations
{
    /// <inheritdoc />
    public partial class AddPasswordToDoctor : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Password",
                table: "Doctors",
                type: "text",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Password",
                table: "Doctors");
        }
    }
}
