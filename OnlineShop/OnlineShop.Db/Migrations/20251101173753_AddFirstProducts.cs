using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace OnlineShop.Db.Migrations
{
    /// <inheritdoc />
    public partial class AddFirstProducts : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "Cost", "Description", "Name" },
                values: new object[] { 200m, "Description2", "Product2" });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "Cost", "Description", "Name" },
                values: new object[] { 300m, "Description3", "Product3" });

            migrationBuilder.InsertData(
                table: "Products",
                columns: new[] { "Id", "Cost", "Description", "FavoriteId", "Name", "PhotoPath" },
                values: new object[] { 1, 100m, "Description1", null, "Product1", "/img/imgDoctor.jpg" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "Cost", "Description", "Name" },
                values: new object[] { 100m, "Description1", "Product1" });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "Cost", "Description", "Name" },
                values: new object[] { 200m, "Description2", "Product2" });

            migrationBuilder.InsertData(
                table: "Products",
                columns: new[] { "Id", "Cost", "Description", "FavoriteId", "Name", "PhotoPath" },
                values: new object[] { 4, 300m, "Description3", null, "Product3", "/img/imgDoctor.jpg" });
        }
    }
}
