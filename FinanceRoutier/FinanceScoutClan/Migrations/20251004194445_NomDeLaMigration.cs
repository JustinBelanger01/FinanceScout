using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FinanceScoutClan.Migrations
{
    /// <inheritdoc />
    public partial class NomDeLaMigration : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Users_Clan_clanId",
                table: "Users");

            migrationBuilder.DropTable(
                name: "Roles");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Clan",
                table: "Clan");

            migrationBuilder.RenameTable(
                name: "Clan",
                newName: "Clans");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Clans",
                table: "Clans",
                column: "Id");

            migrationBuilder.CreateTable(
                name: "CategoriesFinance",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    tms_Creation = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    tms_Modified = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CategoriesFinance", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Transactions",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    nom = table.Column<int>(type: "int", nullable: false),
                    tms_Creation = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    tms_Modified = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Transactions", x => x.Id);
                });

            migrationBuilder.AddForeignKey(
                name: "FK_Users_Clans_clanId",
                table: "Users",
                column: "clanId",
                principalTable: "Clans",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Users_Clans_clanId",
                table: "Users");

            migrationBuilder.DropTable(
                name: "CategoriesFinance");

            migrationBuilder.DropTable(
                name: "Transactions");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Clans",
                table: "Clans");

            migrationBuilder.RenameTable(
                name: "Clans",
                newName: "Clan");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Clan",
                table: "Clan",
                column: "Id");

            migrationBuilder.CreateTable(
                name: "Roles",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    nom = table.Column<int>(type: "int", nullable: false),
                    tms_Creation = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    tms_Modified = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Roles", x => x.Id);
                });

            migrationBuilder.AddForeignKey(
                name: "FK_Users_Clan_clanId",
                table: "Users",
                column: "clanId",
                principalTable: "Clan",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
