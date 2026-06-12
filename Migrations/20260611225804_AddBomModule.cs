using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Individual_project_3_EL.Migrations
{
    /// <inheritdoc />
    public partial class AddBomModule : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Boms",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ModelName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Status = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    MaterialIdsJson = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    MaterialNamesJson = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ConsumptionNormsJson = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Boms", x => x.Id);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Boms");
        }
    }
}
