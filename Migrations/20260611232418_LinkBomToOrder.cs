using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Individual_project_3_EL.Migrations
{
    /// <inheritdoc />
    public partial class LinkBomToOrder : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "OrderId",
                table: "Boms",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "OrderId",
                table: "Boms");
        }
    }
}
