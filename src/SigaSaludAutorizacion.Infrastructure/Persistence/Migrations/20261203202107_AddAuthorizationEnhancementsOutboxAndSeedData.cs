using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace SigaSaludAutorizacion.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddAuthorizationEnhancementsOutboxAndSeedData : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "IdempotencyKey",
                table: "Authorizations",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedAt",
                table: "Authorizations",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AlterColumn<Guid>(
                name: "AuthorizationId",
                table: "AuthorizationDetails",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"),
                oldClrType: typeof(Guid),
                oldType: "uniqueidentifier",
                oldNullable: true);

            migrationBuilder.CreateTable(
                name: "OutboxMessages",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    EventType = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    Payload = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    OccurredAtUtc = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ProcessedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Error = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    RetryCount = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OutboxMessages", x => x.Id);
                });

            migrationBuilder.InsertData(
                table: "Brokers",
                columns: new[] { "Id", "Code", "IdentificationNumber", "IsActive", "Name" },
                values: new object[,]
                {
                    { new Guid("40000000-0000-0000-0000-000000000001"), "BRK-001", "130456789", true, "Corredores de Seguros del Caribe SRL" },
                    { new Guid("40000000-0000-0000-0000-000000000002"), "BRK-002", "131987654", true, "Alianza Estratégica de Seguros SA" }
                });

            migrationBuilder.InsertData(
                table: "ContractingParties",
                columns: new[] { "Id", "Code", "IsActive", "Name", "TaxIdentificationNumber" },
                values: new object[,]
                {
                    { new Guid("30000000-0000-0000-0000-000000000001"), "CTR-001", true, "Corporación Industrial Dominicana SA", "101234567" },
                    { new Guid("30000000-0000-0000-0000-000000000002"), "CTR-002", true, "Grupo Financiero Nacional SRL", "102765432" }
                });

            migrationBuilder.InsertData(
                table: "Providers",
                columns: new[] { "Id", "IdentificationNumber", "IsActive", "Name", "ProviderTypeId" },
                values: new object[,]
                {
                    { new Guid("60000000-0000-0000-0000-000000000001"), "40111223344", true, "Dr. Alejandro Gómez (Cardiología)", new Guid("10000000-0000-0000-0000-000000000001") },
                    { new Guid("60000000-0000-0000-0000-000000000002"), "101556677", true, "Clínica Centro Médico Integral", new Guid("10000000-0000-0000-0000-000000000002") },
                    { new Guid("60000000-0000-0000-0000-000000000003"), "130889900", true, "Farmacia Salud Total", new Guid("10000000-0000-0000-0000-000000000003") },
                    { new Guid("60000000-0000-0000-0000-000000000004"), "101990011", true, "Laboratorio Clínico Referencia", new Guid("10000000-0000-0000-0000-000000000004") }
                });

            migrationBuilder.InsertData(
                table: "Affiliates",
                columns: new[] { "Id", "BrokerId", "ContractingPartyId", "FirstName", "IdentificationNumber", "IsActive", "LastName" },
                values: new object[,]
                {
                    { new Guid("50000000-0000-0000-0000-000000000001"), new Guid("40000000-0000-0000-0000-000000000001"), new Guid("30000000-0000-0000-0000-000000000001"), "Carlos", "00112345678", true, "Mendoza" },
                    { new Guid("50000000-0000-0000-0000-000000000002"), new Guid("40000000-0000-0000-0000-000000000002"), new Guid("30000000-0000-0000-0000-000000000001"), "María", "00187654321", true, "Rodríguez" },
                    { new Guid("50000000-0000-0000-0000-000000000003"), new Guid("40000000-0000-0000-0000-000000000002"), new Guid("30000000-0000-0000-0000-000000000002"), "Luis", "40223456789", true, "Peralta" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Authorizations_IdempotencyKey",
                table: "Authorizations",
                column: "IdempotencyKey",
                unique: true,
                filter: "[IdempotencyKey] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_Affiliates_IdentificationNumber",
                table: "Affiliates",
                column: "IdentificationNumber",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_OutboxMessages_ProcessedAtUtc_OccurredAtUtc",
                table: "OutboxMessages",
                columns: new[] { "ProcessedAtUtc", "OccurredAtUtc" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "OutboxMessages");

            migrationBuilder.DropIndex(
                name: "IX_Authorizations_IdempotencyKey",
                table: "Authorizations");

            migrationBuilder.DropIndex(
                name: "IX_Affiliates_IdentificationNumber",
                table: "Affiliates");

            migrationBuilder.DeleteData(
                table: "Affiliates",
                keyColumn: "Id",
                keyValue: new Guid("50000000-0000-0000-0000-000000000001"));

            migrationBuilder.DeleteData(
                table: "Affiliates",
                keyColumn: "Id",
                keyValue: new Guid("50000000-0000-0000-0000-000000000002"));

            migrationBuilder.DeleteData(
                table: "Affiliates",
                keyColumn: "Id",
                keyValue: new Guid("50000000-0000-0000-0000-000000000003"));

            migrationBuilder.DeleteData(
                table: "Providers",
                keyColumn: "Id",
                keyValue: new Guid("60000000-0000-0000-0000-000000000001"));

            migrationBuilder.DeleteData(
                table: "Providers",
                keyColumn: "Id",
                keyValue: new Guid("60000000-0000-0000-0000-000000000002"));

            migrationBuilder.DeleteData(
                table: "Providers",
                keyColumn: "Id",
                keyValue: new Guid("60000000-0000-0000-0000-000000000003"));

            migrationBuilder.DeleteData(
                table: "Providers",
                keyColumn: "Id",
                keyValue: new Guid("60000000-0000-0000-0000-000000000004"));

            migrationBuilder.DeleteData(
                table: "Brokers",
                keyColumn: "Id",
                keyValue: new Guid("40000000-0000-0000-0000-000000000001"));

            migrationBuilder.DeleteData(
                table: "Brokers",
                keyColumn: "Id",
                keyValue: new Guid("40000000-0000-0000-0000-000000000002"));

            migrationBuilder.DeleteData(
                table: "ContractingParties",
                keyColumn: "Id",
                keyValue: new Guid("30000000-0000-0000-0000-000000000001"));

            migrationBuilder.DeleteData(
                table: "ContractingParties",
                keyColumn: "Id",
                keyValue: new Guid("30000000-0000-0000-0000-000000000002"));

            migrationBuilder.DropColumn(
                name: "IdempotencyKey",
                table: "Authorizations");

            migrationBuilder.DropColumn(
                name: "UpdatedAt",
                table: "Authorizations");

            migrationBuilder.AlterColumn<Guid>(
                name: "AuthorizationId",
                table: "AuthorizationDetails",
                type: "uniqueidentifier",
                nullable: true,
                oldClrType: typeof(Guid),
                oldType: "uniqueidentifier");
        }
    }
}
