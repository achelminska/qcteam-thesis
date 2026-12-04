using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace QCteam.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddTemporarySpecifications : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "temporary_specifications",
                schema: "catalog",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    SpecificationId = table.Column<Guid>(type: "uuid", nullable: true),
                    SpecName = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true),
                    ProductId = table.Column<Guid>(type: "uuid", nullable: true),
                    CategoryId = table.Column<Guid>(type: "uuid", nullable: true),
                    Min = table.Column<decimal>(type: "numeric(12,3)", precision: 12, scale: 3, nullable: true),
                    Max = table.Column<decimal>(type: "numeric(12,3)", precision: 12, scale: 3, nullable: true),
                    Unit = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    Note = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    ExpiresAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    EndedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    EndedHow = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: true),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    DeletedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_temporary_specifications", x => x.Id);
                    table.CheckConstraint("CK_temporary_specifications_ended", "(\"EndedAt\" IS NULL) = (\"EndedHow\" IS NULL)");
                    table.CheckConstraint("CK_temporary_specifications_ended_how", "\"EndedHow\" IS NULL OR \"EndedHow\" IN ('Expired', 'Replaced', 'Cleared')");
                    table.CheckConstraint("CK_temporary_specifications_limits", "(\"Min\" IS NOT NULL OR \"Max\" IS NOT NULL) AND (\"Min\" IS NULL OR \"Max\" IS NULL OR \"Min\" <= \"Max\")");
                    table.CheckConstraint("CK_temporary_specifications_single_owner", "(\"ProductId\" IS NULL) <> (\"CategoryId\" IS NULL)");
                    table.CheckConstraint("CK_temporary_specifications_target", "\"SpecificationId\" IS NOT NULL OR \"SpecName\" IS NOT NULL");
                    table.ForeignKey(
                        name: "FK_temporary_specifications_categories_CategoryId",
                        column: x => x.CategoryId,
                        principalSchema: "catalog",
                        principalTable: "categories",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_temporary_specifications_products_ProductId",
                        column: x => x.ProductId,
                        principalSchema: "catalog",
                        principalTable: "products",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_temporary_specifications_specifications_SpecificationId",
                        column: x => x.SpecificationId,
                        principalSchema: "catalog",
                        principalTable: "specifications",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_temporary_specifications_CategoryId",
                schema: "catalog",
                table: "temporary_specifications",
                column: "CategoryId");

            migrationBuilder.CreateIndex(
                name: "IX_temporary_specifications_ProductId",
                schema: "catalog",
                table: "temporary_specifications",
                column: "ProductId");

            migrationBuilder.CreateIndex(
                name: "IX_temporary_specifications_SpecificationId",
                schema: "catalog",
                table: "temporary_specifications",
                column: "SpecificationId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "temporary_specifications",
                schema: "catalog");
        }
    }
}
