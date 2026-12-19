using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ugoing.Migrations
{
    /// <inheritdoc />
    public partial class AddCompletedRideDate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "CompletedRideDate",
                table: "Rides",
                type: "datetime2",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CompletedRideDate",
                table: "Rides");
        }
    }
}
