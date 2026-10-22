using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ugoing.Migrations
{
    /// <inheritdoc />
    public partial class AddRideCreator : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "CreatedByUserId",
                table: "Rides",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Rides_CreatedByUserId",
                table: "Rides",
                column: "CreatedByUserId");

            migrationBuilder.AddForeignKey(
                name: "FK_Rides_AspNetUsers_CreatedByUserId",
                table: "Rides",
                column: "CreatedByUserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Rides_AspNetUsers_CreatedByUserId",
                table: "Rides");

            migrationBuilder.DropIndex(
                name: "IX_Rides_CreatedByUserId",
                table: "Rides");

            migrationBuilder.DropColumn(
                name: "CreatedByUserId",
                table: "Rides");
        }
    }
}
