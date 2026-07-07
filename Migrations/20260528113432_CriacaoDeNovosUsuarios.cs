using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace equipamentosAPI.Migrations
{
    /// <inheritdoc />
    public partial class CriacaoDeNovosUsuarios : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Usuarios",
                keyColumn: "Id",
                keyValue: new Guid("4da291f6-22b9-4337-9bfb-af81411185c0"));

            migrationBuilder.InsertData(
                table: "Usuarios",
                columns: new[] { "Id", "DataCriacao", "Email", "Nome", "SenhaHash" },
                values: new object[] { new Guid("2e725dde-e359-4b97-aed4-f2f28e828b46"), new DateTime(2026, 5, 28, 8, 34, 30, 821, DateTimeKind.Local).AddTicks(2935), "admin@equipamentos.com", "Admin", "$2a$11$GZ8He85QNuK819EPygD9.up5m08AwPJ.01XcK0DktWDsBg7nssxwu" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Usuarios",
                keyColumn: "Id",
                keyValue: new Guid("2e725dde-e359-4b97-aed4-f2f28e828b46"));

            migrationBuilder.InsertData(
                table: "Usuarios",
                columns: new[] { "Id", "DataCriacao", "Email", "Nome", "SenhaHash" },
                values: new object[] { new Guid("4da291f6-22b9-4337-9bfb-af81411185c0"), new DateTime(2026, 5, 28, 8, 25, 47, 616, DateTimeKind.Local).AddTicks(2377), "admin@equipamentos.com", "Admin", "$2a$11$n6wzGormhAEARmnpf3REIuynk/9/6BPHKYzc9jCRtsgxf4Yatjsny" });
        }
    }
}
