using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace LiquorShop.Migrations
{
    /// <inheritdoc />
    public partial class RenameDescToDescription : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Desc",
                table: "Sliders",
                newName: "Description");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Description",
                table: "Sliders",
                newName: "Desc");
        }
    }
}
