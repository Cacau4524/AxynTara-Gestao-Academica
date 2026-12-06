using System;
using Microsoft.EntityFrameworkCore.Migrations;
using MySql.EntityFrameworkCore.Metadata;

#nullable disable

namespace Sprint3.Migrations
{
    /// <inheritdoc />
    public partial class RegistroDeAuditoria : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "audit_records",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySQL:ValueGenerationStrategy", MySQLValueGenerationStrategy.IdentityColumn),
                    ActorAccountId = table.Column<int>(type: "int", nullable: false),
                    ActorRole = table.Column<string>(type: "varchar(32)", maxLength: 32, nullable: false),
                    Action = table.Column<string>(type: "varchar(10)", maxLength: 10, nullable: false),
                    Resource = table.Column<string>(type: "varchar(180)", maxLength: 180, nullable: false),
                    TargetId = table.Column<int>(type: "int", nullable: true),
                    TraceId = table.Column<string>(type: "varchar(64)", maxLength: 64, nullable: false),
                    OccurredAtUtc = table.Column<DateTime>(type: "datetime(6)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_audit_records", x => x.Id);
                })
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.CreateIndex(
                name: "IX_audit_records_ActorAccountId",
                table: "audit_records",
                column: "ActorAccountId");

            migrationBuilder.CreateIndex(
                name: "IX_audit_records_OccurredAtUtc",
                table: "audit_records",
                column: "OccurredAtUtc");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "audit_records");
        }
    }
}
