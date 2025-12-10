using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace CustomerApp.Migrations
{
    /// <inheritdoc />
    public partial class SeedCustomerData : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Customers",
                columns: new[] { "Id", "Address", "Age", "Name" },
                values: new object[,]
                {
                    { new Guid("170bbf86-1e4b-41a8-8d62-e67b2948f759"), "3 John Street, Pretoria", 33, "Tom Bradwin" },
                    { new Guid("d7e1c16b-d699-4cfc-862f-46cff8f9d404"), "4 George Street, Pretoria", 24, "Thabiso Moshotho" },
                    { new Guid("e92ac3f3-6f45-40a7-abdf-f507c741079a"), "3 John Street, Pretoria", 23, "Thabo Moshotho" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Customers",
                keyColumn: "Id",
                keyValue: new Guid("170bbf86-1e4b-41a8-8d62-e67b2948f759"));

            migrationBuilder.DeleteData(
                table: "Customers",
                keyColumn: "Id",
                keyValue: new Guid("d7e1c16b-d699-4cfc-862f-46cff8f9d404"));

            migrationBuilder.DeleteData(
                table: "Customers",
                keyColumn: "Id",
                keyValue: new Guid("e92ac3f3-6f45-40a7-abdf-f507c741079a"));
        }
    }
}
