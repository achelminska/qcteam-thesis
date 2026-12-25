using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace QCteam.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddInspectionTypes : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.EnsureSchema(
                name: "forms");

            migrationBuilder.CreateTable(
                name: "inspection_types",
                schema: "forms",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Name = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    Description = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: true),
                    Color = table.Column<string>(type: "character varying(7)", maxLength: 7, nullable: true),
                    SortOrder = table.Column<int>(type: "integer", nullable: false),
                    AutoAccept = table.Column<bool>(type: "boolean", nullable: false),
                    AllowedByDefault = table.Column<bool>(type: "boolean", nullable: false),
                    HasSummaryStep = table.Column<bool>(type: "boolean", nullable: false),
                    ReasonMode = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: false),
                    Reasons = table.Column<string>(type: "jsonb", nullable: false),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    DeletedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_inspection_types", x => x.Id);
                    table.CheckConstraint("CK_inspection_types_color", "\"Color\" IS NULL OR \"Color\" ~ '^#[0-9A-Fa-f]{6}$'");
                    table.CheckConstraint("CK_inspection_types_reason_mode", "\"ReasonMode\" IN ('None', 'Optional', 'Required')");
                    table.CheckConstraint("CK_inspection_types_reasons", "(\"ReasonMode\" = 'None') = (jsonb_array_length(\"Reasons\") = 0)");
                });

            migrationBuilder.CreateIndex(
                name: "IX_inspection_types_Name",
                schema: "forms",
                table: "inspection_types",
                column: "Name",
                unique: true,
                filter: "\"DeletedAt\" IS NULL");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "inspection_types",
                schema: "forms");
        }
    }
}
