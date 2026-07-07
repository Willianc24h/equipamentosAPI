using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace equipamentosAPI.Migrations
{
    /// <inheritdoc />
    public partial class CriacaoDeNovosUsuariosDB : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Usuarios",
                keyColumn: "Id",
                keyValue: new Guid("2e725dde-e359-4b97-aed4-f2f28e828b46"));

            migrationBuilder.InsertData(
                table: "Usuarios",
                columns: new[] { "Id", "DataCriacao", "Email", "Nome", "SenhaHash" },
                values: new object[] { new Guid("9c6aa6c4-9c4c-464a-ac6d-a1f1f042e0c4"), new DateTime(2026, 5, 28, 0, 0, 0, 0, DateTimeKind.Unspecified), "tecnologia@central24horas.com.br", "Tecnologia", "$2a$11$mTfYrOML1yBGriE8UYjIMOKhXKl83bOqoQjtW2LG63Xd1jNTG8092" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Usuarios",
                keyColumn: "Id",
                keyValue: new Guid("9c6aa6c4-9c4c-464a-ac6d-a1f1f042e0c4"));

            migrationBuilder.InsertData(
                table: "Usuarios",
                columns: new[] { "Id", "DataCriacao", "Email", "Nome", "SenhaHash" },
                values: new object[] { new Guid("2e725dde-e359-4b97-aed4-f2f28e828b46"), new DateTime(2026, 5, 28, 8, 34, 30, 821, DateTimeKind.Local).AddTicks(2935), "admin@equipamentos.com", "Admin", "$2a$11$GZ8He85QNuK819EPygD9.up5m08AwPJ.01XcK0DktWDsBg7nssxwu" });
        }
    }
}
