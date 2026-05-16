using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PhoneShop.Migrations
{
    /// <inheritdoc />
    public partial class v3 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_OrderDatails_Orders_OrderId",
                table: "OrderDatails");

            migrationBuilder.DropForeignKey(
                name: "FK_OrderDatails_Products_ProductId",
                table: "OrderDatails");

            migrationBuilder.DropPrimaryKey(
                name: "PK_OrderDatails",
                table: "OrderDatails");

            migrationBuilder.RenameTable(
                name: "OrderDatails",
                newName: "OrderDetails");

            migrationBuilder.RenameIndex(
                name: "IX_OrderDatails_ProductId",
                table: "OrderDetails",
                newName: "IX_OrderDetails_ProductId");

            migrationBuilder.RenameIndex(
                name: "IX_OrderDatails_OrderId",
                table: "OrderDetails",
                newName: "IX_OrderDetails_OrderId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_OrderDetails",
                table: "OrderDetails",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_OrderDetails_Orders_OrderId",
                table: "OrderDetails",
                column: "OrderId",
                principalTable: "Orders",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_OrderDetails_Products_ProductId",
                table: "OrderDetails",
                column: "ProductId",
                principalTable: "Products",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_OrderDetails_Orders_OrderId",
                table: "OrderDetails");

            migrationBuilder.DropForeignKey(
                name: "FK_OrderDetails_Products_ProductId",
                table: "OrderDetails");

            migrationBuilder.DropPrimaryKey(
                name: "PK_OrderDetails",
                table: "OrderDetails");

            migrationBuilder.RenameTable(
                name: "OrderDetails",
                newName: "OrderDatails");

            migrationBuilder.RenameIndex(
                name: "IX_OrderDetails_ProductId",
                table: "OrderDatails",
                newName: "IX_OrderDatails_ProductId");

            migrationBuilder.RenameIndex(
                name: "IX_OrderDetails_OrderId",
                table: "OrderDatails",
                newName: "IX_OrderDatails_OrderId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_OrderDatails",
                table: "OrderDatails",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_OrderDatails_Orders_OrderId",
                table: "OrderDatails",
                column: "OrderId",
                principalTable: "Orders",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_OrderDatails_Products_ProductId",
                table: "OrderDatails",
                column: "ProductId",
                principalTable: "Products",
                principalColumn: "Id");
        }
    }
}
