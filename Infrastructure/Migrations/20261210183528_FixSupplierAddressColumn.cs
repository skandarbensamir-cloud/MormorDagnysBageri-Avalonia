using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class FixSupplierAddressColumn : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_supplieraddresses_Suppliers_supplier_Id",
                table: "supplieraddresses");

            migrationBuilder.RenameColumn(
                name: "supplier_Id",
                table: "supplieraddresses",
                newName: "supplier_id");

            migrationBuilder.RenameIndex(
                name: "IX_supplieraddresses_supplier_Id",
                table: "supplieraddresses",
                newName: "IX_supplieraddresses_supplier_id");

            migrationBuilder.AddForeignKey(
                name: "FK_supplieraddresses_Suppliers_supplier_id",
                table: "supplieraddresses",
                column: "supplier_id",
                principalTable: "Suppliers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_supplieraddresses_Suppliers_supplier_id",
                table: "supplieraddresses");

            migrationBuilder.RenameColumn(
                name: "supplier_id",
                table: "supplieraddresses",
                newName: "supplier_Id");

            migrationBuilder.RenameIndex(
                name: "IX_supplieraddresses_supplier_id",
                table: "supplieraddresses",
                newName: "IX_supplieraddresses_supplier_Id");

            migrationBuilder.AddForeignKey(
                name: "FK_supplieraddresses_Suppliers_supplier_Id",
                table: "supplieraddresses",
                column: "supplier_Id",
                principalTable: "Suppliers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
