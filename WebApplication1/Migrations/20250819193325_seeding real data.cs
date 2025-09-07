using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace WebApplication1.Migrations
{
    /// <inheritdoc />
    public partial class seedingrealdata : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Difficulties",
                keyColumn: "Id",
                keyValue: new Guid("262fcf9d-b2f3-4e3e-b287-b92686edf710"));

            migrationBuilder.DeleteData(
                table: "Difficulties",
                keyColumn: "Id",
                keyValue: new Guid("b88420d7-da0b-4f72-98f7-d772f1cc178e"));

            migrationBuilder.DeleteData(
                table: "Difficulties",
                keyColumn: "Id",
                keyValue: new Guid("f6438e4d-1639-4d0d-bb63-972ee0c93eef"));

            migrationBuilder.DeleteData(
                table: "Regions",
                keyColumn: "Id",
                keyValue: new Guid("a6f5ec4e-6c28-4f14-ad0a-101820ce9fdd"));

            migrationBuilder.InsertData(
                table: "Difficulties",
                columns: new[] { "Id", "Name" },
                values: new object[,]
                {
                    { new Guid("1901dd0c-0944-4401-9c7e-0b84737055de"), "Easy" },
                    { new Guid("3098d571-6317-49f9-81e6-932eebaa85f6"), "Hard" },
                    { new Guid("4fb90402-6fb9-4cde-96e4-35cd655f72ad"), "Medium" }
                });

            migrationBuilder.InsertData(
                table: "Regions",
                columns: new[] { "Id", "Code", "Name", "RegionImageUrl" },
                values: new object[] { new Guid("943aea72-187f-4cad-8a74-2910cba6bb42"), "IB", "Oyo", "Oyo.png" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Difficulties",
                keyColumn: "Id",
                keyValue: new Guid("1901dd0c-0944-4401-9c7e-0b84737055de"));

            migrationBuilder.DeleteData(
                table: "Difficulties",
                keyColumn: "Id",
                keyValue: new Guid("3098d571-6317-49f9-81e6-932eebaa85f6"));

            migrationBuilder.DeleteData(
                table: "Difficulties",
                keyColumn: "Id",
                keyValue: new Guid("4fb90402-6fb9-4cde-96e4-35cd655f72ad"));

            migrationBuilder.DeleteData(
                table: "Regions",
                keyColumn: "Id",
                keyValue: new Guid("943aea72-187f-4cad-8a74-2910cba6bb42"));

            migrationBuilder.InsertData(
                table: "Difficulties",
                columns: new[] { "Id", "Name" },
                values: new object[,]
                {
                    { new Guid("262fcf9d-b2f3-4e3e-b287-b92686edf710"), "Easy" },
                    { new Guid("b88420d7-da0b-4f72-98f7-d772f1cc178e"), "Hard" },
                    { new Guid("f6438e4d-1639-4d0d-bb63-972ee0c93eef"), "Medium" }
                });

            migrationBuilder.InsertData(
                table: "Regions",
                columns: new[] { "Id", "Code", "Name", "RegionImageUrl" },
                values: new object[] { new Guid("a6f5ec4e-6c28-4f14-ad0a-101820ce9fdd"), "IB", "Oyo", "Oyo.png" });
        }
    }
}
