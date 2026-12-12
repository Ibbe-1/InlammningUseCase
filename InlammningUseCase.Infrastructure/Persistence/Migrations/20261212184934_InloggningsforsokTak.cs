using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace InlammningUseCase.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class InloggningsforsokTak : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "LoginAttempts",
                columns: table => new
                {
                    Email = table.Column<string>(type: "TEXT", maxLength: 320, nullable: false),
                    Missar = table.Column<int>(type: "INTEGER", nullable: false),
                    SenasteMissen = table.Column<DateTimeOffset>(type: "TEXT", nullable: true),
                    LåstTill = table.Column<DateTimeOffset>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LoginAttempts", x => x.Email);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "LoginAttempts");
        }
    }
}
