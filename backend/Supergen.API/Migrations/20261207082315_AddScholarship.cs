using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Supergen.API.Migrations
{
    /// <inheritdoc />
    public partial class AddScholarship : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "ScholarshipId",
                table: "Applications",
                type: "int",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "Scholarships",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Title = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    IsOpen = table.Column<bool>(type: "bit", nullable: false),
                    Deadline = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Scholarships", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Applications_ScholarshipId",
                table: "Applications",
                column: "ScholarshipId");

            migrationBuilder.AddForeignKey(
                name: "FK_Applications_Scholarships_ScholarshipId",
                table: "Applications",
                column: "ScholarshipId",
                principalTable: "Scholarships",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Applications_Scholarships_ScholarshipId",
                table: "Applications");

            migrationBuilder.DropTable(
                name: "Scholarships");

            migrationBuilder.DropIndex(
                name: "IX_Applications_ScholarshipId",
                table: "Applications");

            migrationBuilder.DropColumn(
                name: "ScholarshipId",
                table: "Applications");
        }
    }
}
