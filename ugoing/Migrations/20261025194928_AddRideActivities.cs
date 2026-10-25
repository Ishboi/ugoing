using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ugoing.Migrations
{
    /// <inheritdoc />
    public partial class AddRideActivities : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Activities",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Activities", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ActivityRide",
                columns: table => new
                {
                    ActivitiesId = table.Column<int>(type: "int", nullable: false),
                    RidesId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ActivityRide", x => new { x.ActivitiesId, x.RidesId });
                    table.ForeignKey(
                        name: "FK_ActivityRide_Activities_ActivitiesId",
                        column: x => x.ActivitiesId,
                        principalTable: "Activities",   
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ActivityRide_Rides_RidesId",
                        column: x => x.RidesId,
                        principalTable: "Rides",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.Sql(@"
                INSERT INTO [Activities] ([Name])
                VALUES (N'Anything');

                INSERT INTO [ActivityRide] ([ActivitiesId], [RidesId])
                SELECT a.[Id], r.[Id]
                FROM [Activities] AS a
                CROSS JOIN [Rides] AS r
                WHERE a.[Name] = N'Anything';
            ");

            migrationBuilder.CreateIndex(
                name: "IX_Activities_Name",
                table: "Activities",
                column: "Name",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ActivityRide_RidesId",
                table: "ActivityRide",
                column: "RidesId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ActivityRide");

            migrationBuilder.DropTable(
                name: "Activities");
        }
    }
}
