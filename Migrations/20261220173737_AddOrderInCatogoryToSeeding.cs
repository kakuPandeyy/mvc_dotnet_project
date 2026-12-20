using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace bookStore.Migrations
{
    /// <inheritdoc />
    public partial class AddOrderInCatogoryToSeeding : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "index",
                keyValue: 1,
                column: "Order",
                value: 1);

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "index",
                keyValue: 2,
                column: "Order",
                value: 2);

            migrationBuilder.InsertData(
                table: "Categories",
                columns: new[] { "index", "Name", "Order" },
                values: new object[] { 3, "Fantacy", 3 });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "index",
                keyValue: 3);

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "index",
                keyValue: 1,
                column: "Order",
                value: 0);

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "index",
                keyValue: 2,
                column: "Order",
                value: 0);
        }
    }
}
