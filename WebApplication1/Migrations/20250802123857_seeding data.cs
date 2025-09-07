using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace WebApplication1.Migrations
{
    /// <inheritdoc />
    public partial class seedingdata : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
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
                values: new object[,]
                {
                    { new Guid("1c6038e3-0629-420b-9eb7-b8af8c540e00"), "OS", "Osun", "Osun.png" },
                    { new Guid("74609865-2777-49dc-93bd-19ec8c8d9a79"), "OG", "Ogun", "Ogun.png" },
                    { new Guid("a6f5ec4e-6c28-4f14-ad0a-101820ce9fdd"), "IB", "Oyo", "Oyo.png" },
                    { new Guid("a8a648d1-1ddf-4bf4-9594-77b2a08cd291"), "LAG", "Lagos", "Lagos.png" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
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
                keyValue: new Guid("1c6038e3-0629-420b-9eb7-b8af8c540e00"));

            migrationBuilder.DeleteData(
                table: "Regions",
                keyColumn: "Id",
                keyValue: new Guid("74609865-2777-49dc-93bd-19ec8c8d9a79"));

            migrationBuilder.DeleteData(
                table: "Regions",
                keyColumn: "Id",
                keyValue: new Guid("a6f5ec4e-6c28-4f14-ad0a-101820ce9fdd"));

            migrationBuilder.DeleteData(
                table: "Regions",
                keyColumn: "Id",
                keyValue: new Guid("a8a648d1-1ddf-4bf4-9594-77b2a08cd291"));
        }
    }
}
