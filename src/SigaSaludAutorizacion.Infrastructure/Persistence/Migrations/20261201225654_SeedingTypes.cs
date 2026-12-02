using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace SigaSaludAutorizacion.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class SeedingTypes : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "ProviderTypes",
                columns: new[] { "Id", "Code", "IsActive", "Name" },
                values: new object[,]
                {
                    { new Guid("10000000-0000-0000-0000-000000000001"), "MED", true, "Médico" },
                    { new Guid("10000000-0000-0000-0000-000000000002"), "CLI", true, "Clínica" },
                    { new Guid("10000000-0000-0000-0000-000000000003"), "FAR", true, "Farmacia" },
                    { new Guid("10000000-0000-0000-0000-000000000004"), "LAB", true, "Laboratorio" }
                });

            migrationBuilder.InsertData(
                table: "ServiceTypes",
                columns: new[] { "Id", "Code", "IsActive", "Name" },
                values: new object[,]
                {
                    { new Guid("20000000-0000-0000-0000-000000000001"), "CON", true, "Consulta" },
                    { new Guid("20000000-0000-0000-0000-000000000002"), "EME", true, "Emergencia" },
                    { new Guid("20000000-0000-0000-0000-000000000003"), "HOS", true, "Hospitalización" },
                    { new Guid("20000000-0000-0000-0000-000000000004"), "LAB", true, "Laboratorio" },
                    { new Guid("20000000-0000-0000-0000-000000000005"), "IMG", true, "Imágenes" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "ProviderTypes",
                keyColumn: "Id",
                keyValue: new Guid("10000000-0000-0000-0000-000000000001"));

            migrationBuilder.DeleteData(
                table: "ProviderTypes",
                keyColumn: "Id",
                keyValue: new Guid("10000000-0000-0000-0000-000000000002"));

            migrationBuilder.DeleteData(
                table: "ProviderTypes",
                keyColumn: "Id",
                keyValue: new Guid("10000000-0000-0000-0000-000000000003"));

            migrationBuilder.DeleteData(
                table: "ProviderTypes",
                keyColumn: "Id",
                keyValue: new Guid("10000000-0000-0000-0000-000000000004"));

            migrationBuilder.DeleteData(
                table: "ServiceTypes",
                keyColumn: "Id",
                keyValue: new Guid("20000000-0000-0000-0000-000000000001"));

            migrationBuilder.DeleteData(
                table: "ServiceTypes",
                keyColumn: "Id",
                keyValue: new Guid("20000000-0000-0000-0000-000000000002"));

            migrationBuilder.DeleteData(
                table: "ServiceTypes",
                keyColumn: "Id",
                keyValue: new Guid("20000000-0000-0000-0000-000000000003"));

            migrationBuilder.DeleteData(
                table: "ServiceTypes",
                keyColumn: "Id",
                keyValue: new Guid("20000000-0000-0000-0000-000000000004"));

            migrationBuilder.DeleteData(
                table: "ServiceTypes",
                keyColumn: "Id",
                keyValue: new Guid("20000000-0000-0000-0000-000000000005"));
        }
    }
}
