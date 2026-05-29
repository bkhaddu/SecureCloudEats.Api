using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SecureCloudEats.Api.Migrations
{
    /// <inheritdoc />
    public partial class AddReadPerformanceIndexes : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Orders_UserId",
                table: "Orders");

            migrationBuilder.DropIndex(
                name: "IX_FoodItems_RestaurantId",
                table: "FoodItems");

            migrationBuilder.CreateIndex(
                name: "IX_Restaurants_IsActive_Name",
                table: "Restaurants",
                columns: new[] { "IsActive", "Name" });

            migrationBuilder.CreateIndex(
                name: "IX_Orders_UserId_CreatedAtUtc",
                table: "Orders",
                columns: new[] { "UserId", "CreatedAtUtc" });

            migrationBuilder.CreateIndex(
                name: "IX_FoodItems_RestaurantId_IsAvailable_Name",
                table: "FoodItems",
                columns: new[] { "RestaurantId", "IsAvailable", "Name" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Restaurants_IsActive_Name",
                table: "Restaurants");

            migrationBuilder.DropIndex(
                name: "IX_Orders_UserId_CreatedAtUtc",
                table: "Orders");

            migrationBuilder.DropIndex(
                name: "IX_FoodItems_RestaurantId_IsAvailable_Name",
                table: "FoodItems");

            migrationBuilder.CreateIndex(
                name: "IX_Orders_UserId",
                table: "Orders",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_FoodItems_RestaurantId",
                table: "FoodItems",
                column: "RestaurantId");
        }
    }
}
