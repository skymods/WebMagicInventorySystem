using Microsoft.EntityFrameworkCore.Migrations;
using System;
using System.Collections.Generic;

namespace WebMagicInventorySystem.Data.Migrations
{
    public partial class update_OwnerInventory : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_StoreInventories_Product_ProductID",
                table: "StoreInventories");

            migrationBuilder.DropForeignKey(
                name: "FK_StoreInventories_Store_StoreID",
                table: "StoreInventories");

            migrationBuilder.DropPrimaryKey(
                name: "PK_StoreInventories",
                table: "StoreInventories");

            migrationBuilder.RenameTable(
                name: "StoreInventories",
                newName: "StoreInventory");

            migrationBuilder.RenameIndex(
                name: "IX_StoreInventories_StoreID",
                table: "StoreInventory",
                newName: "IX_StoreInventory_StoreID");

            migrationBuilder.AddPrimaryKey(
                name: "PK_StoreInventory",
                table: "StoreInventory",
                columns: new[] { "ProductID", "StoreID" });

            migrationBuilder.AddForeignKey(
                name: "FK_StoreInventory_Product_ProductID",
                table: "StoreInventory",
                column: "ProductID",
                principalTable: "Product",
                principalColumn: "ProductID",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_StoreInventory_Store_StoreID",
                table: "StoreInventory",
                column: "StoreID",
                principalTable: "Store",
                principalColumn: "StoreID",
                onDelete: ReferentialAction.Cascade);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_StoreInventory_Product_ProductID",
                table: "StoreInventory");

            migrationBuilder.DropForeignKey(
                name: "FK_StoreInventory_Store_StoreID",
                table: "StoreInventory");

            migrationBuilder.DropPrimaryKey(
                name: "PK_StoreInventory",
                table: "StoreInventory");

            migrationBuilder.RenameTable(
                name: "StoreInventory",
                newName: "StoreInventories");

            migrationBuilder.RenameIndex(
                name: "IX_StoreInventory_StoreID",
                table: "StoreInventories",
                newName: "IX_StoreInventories_StoreID");

            migrationBuilder.AddPrimaryKey(
                name: "PK_StoreInventories",
                table: "StoreInventories",
                columns: new[] { "ProductID", "StoreID" });

            migrationBuilder.AddForeignKey(
                name: "FK_StoreInventories_Product_ProductID",
                table: "StoreInventories",
                column: "ProductID",
                principalTable: "Product",
                principalColumn: "ProductID",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_StoreInventories_Store_StoreID",
                table: "StoreInventories",
                column: "StoreID",
                principalTable: "Store",
                principalColumn: "StoreID",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
