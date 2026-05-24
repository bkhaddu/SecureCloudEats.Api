using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SecureCloudEats.Api.Migrations
{
    /// <inheritdoc />
    public partial class AddDeliveryTracking : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "DeliveryTrackings",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    OrderId = table.Column<int>(type: "int", nullable: false),
                    PickupLatitude = table.Column<decimal>(type: "decimal(10,7)", nullable: false),
                    PickupLongitude = table.Column<decimal>(type: "decimal(10,7)", nullable: false),
                    DropLatitude = table.Column<decimal>(type: "decimal(10,7)", nullable: false),
                    DropLongitude = table.Column<decimal>(type: "decimal(10,7)", nullable: false),
                    CurrentLatitude = table.Column<decimal>(type: "decimal(10,7)", nullable: false),
                    CurrentLongitude = table.Column<decimal>(type: "decimal(10,7)", nullable: false),
                    Status = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    UpdatedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DeliveryTrackings", x => x.Id);
                    table.ForeignKey(
                        name: "FK_DeliveryTrackings_Orders_OrderId",
                        column: x => x.OrderId,
                        principalTable: "Orders",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_DeliveryTrackings_OrderId",
                table: "DeliveryTrackings",
                column: "OrderId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "DeliveryTrackings");
        }
    }
}
