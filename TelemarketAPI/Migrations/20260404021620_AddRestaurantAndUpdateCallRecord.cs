using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace TelemarketAPI.Migrations
{
    /// <inheritdoc />
    public partial class AddRestaurantAndUpdateCallRecord : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "RestaurantName",
                table: "Calls",
                newName: "ContactNumber");

            migrationBuilder.RenameColumn(
                name: "PhoneNumber",
                table: "Calls",
                newName: "ContactName");

            migrationBuilder.AddColumn<DateTime>(
                name: "ActionDate",
                table: "Calls",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Actions",
                table: "Calls",
                type: "text",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<int>(
                name: "RestaurantId",
                table: "Calls",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateTable(
                name: "Restaurants",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Name = table.Column<string>(type: "text", nullable: false),
                    Address = table.Column<string>(type: "text", nullable: false),
                    ContactNumber = table.Column<string>(type: "text", nullable: false),
                    ContactPerson = table.Column<string>(type: "text", nullable: false),
                    ContactPersonRole = table.Column<string>(type: "text", nullable: false),
                    Status = table.Column<string>(type: "text", nullable: false),
                    Notes = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Restaurants", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Calls_RestaurantId",
                table: "Calls",
                column: "RestaurantId");

            migrationBuilder.AddForeignKey(
                name: "FK_Calls_Restaurants_RestaurantId",
                table: "Calls",
                column: "RestaurantId",
                principalTable: "Restaurants",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Calls_Restaurants_RestaurantId",
                table: "Calls");

            migrationBuilder.DropTable(
                name: "Restaurants");

            migrationBuilder.DropIndex(
                name: "IX_Calls_RestaurantId",
                table: "Calls");

            migrationBuilder.DropColumn(
                name: "ActionDate",
                table: "Calls");

            migrationBuilder.DropColumn(
                name: "Actions",
                table: "Calls");

            migrationBuilder.DropColumn(
                name: "RestaurantId",
                table: "Calls");

            migrationBuilder.RenameColumn(
                name: "ContactNumber",
                table: "Calls",
                newName: "RestaurantName");

            migrationBuilder.RenameColumn(
                name: "ContactName",
                table: "Calls",
                newName: "PhoneNumber");
        }
    }
}
