using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace project.Migrations
{
    /// <inheritdoc />
    public partial class AddSeedData : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Shapes",
                columns: new[] { "ShapeId", "Area", "CalculationDate", "Perimeter", "Type" },
                values: new object[,]
                {
                    { 1, 50.0, new DateTime(2024, 2, 19, 2, 0, 17, 281, DateTimeKind.Local).AddTicks(9316), 30.0, "Rektangel" },
                    { 2, 40.0, new DateTime(2024, 2, 19, 2, 0, 17, 281, DateTimeKind.Local).AddTicks(9375), 20.0, "Romb" },
                    { 3, 50.0, new DateTime(2024, 2, 19, 2, 0, 17, 281, DateTimeKind.Local).AddTicks(9378), 30.0, "Parallellogram" },
                    { 4, 20.0, new DateTime(2024, 2, 19, 2, 0, 17, 281, DateTimeKind.Local).AddTicks(9381), 18.0, "Triangel" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Shapes",
                keyColumn: "ShapeId",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Shapes",
                keyColumn: "ShapeId",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Shapes",
                keyColumn: "ShapeId",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Shapes",
                keyColumn: "ShapeId",
                keyValue: 4);
        }
    }
}
