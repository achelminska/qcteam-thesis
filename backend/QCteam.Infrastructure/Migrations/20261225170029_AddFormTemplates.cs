using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace QCteam.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddFormTemplates : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "form_templates",
                schema: "forms",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    InspectionTypeId = table.Column<Guid>(type: "uuid", nullable: false),
                    Scope = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: false),
                    CategoryId = table.Column<Guid>(type: "uuid", nullable: true),
                    ProductId = table.Column<Guid>(type: "uuid", nullable: true),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    DeletedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_form_templates", x => x.Id);
                    table.CheckConstraint("CK_form_templates_scope", "\"Scope\" IN ('Global', 'Category', 'Product')");
                    table.CheckConstraint("CK_form_templates_target", "(\"Scope\" = 'Global' AND \"CategoryId\" IS NULL AND \"ProductId\" IS NULL) OR (\"Scope\" = 'Category' AND \"CategoryId\" IS NOT NULL AND \"ProductId\" IS NULL) OR (\"Scope\" = 'Product' AND \"CategoryId\" IS NULL AND \"ProductId\" IS NOT NULL)");
                    table.ForeignKey(
                        name: "FK_form_templates_categories_CategoryId",
                        column: x => x.CategoryId,
                        principalSchema: "catalog",
                        principalTable: "categories",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_form_templates_inspection_types_InspectionTypeId",
                        column: x => x.InspectionTypeId,
                        principalSchema: "forms",
                        principalTable: "inspection_types",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_form_templates_products_ProductId",
                        column: x => x.ProductId,
                        principalSchema: "catalog",
                        principalTable: "products",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "form_modules",
                schema: "forms",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    TemplateId = table.Column<Guid>(type: "uuid", nullable: false),
                    Name = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    SortOrder = table.Column<int>(type: "integer", nullable: false),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    DeletedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_form_modules", x => x.Id);
                    table.ForeignKey(
                        name: "FK_form_modules_form_templates_TemplateId",
                        column: x => x.TemplateId,
                        principalSchema: "forms",
                        principalTable: "form_templates",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "form_fields",
                schema: "forms",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    ModuleId = table.Column<Guid>(type: "uuid", nullable: false),
                    Type = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: false),
                    Label = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    HelperText = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    Required = table.Column<bool>(type: "boolean", nullable: false),
                    SortOrder = table.Column<int>(type: "integer", nullable: false),
                    MeasurementCount = table.Column<int>(type: "integer", nullable: false),
                    MeasureBasis = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: true),
                    Min = table.Column<decimal>(type: "numeric(12,3)", precision: 12, scale: 3, nullable: true),
                    Max = table.Column<decimal>(type: "numeric(12,3)", precision: 12, scale: 3, nullable: true),
                    SpecificationId = table.Column<Guid>(type: "uuid", nullable: true),
                    SpecName = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true),
                    DictionaryId = table.Column<Guid>(type: "uuid", nullable: true),
                    AllowPhotos = table.Column<bool>(type: "boolean", nullable: false),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    DeletedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_form_fields", x => x.Id);
                    table.CheckConstraint("CK_form_fields_dictionary", "(\"Type\" = 'List') = (\"DictionaryId\" IS NOT NULL)");
                    table.CheckConstraint("CK_form_fields_limits", "(\"Type\" = 'Number' AND (\"Min\" IS NULL OR \"Max\" IS NULL OR \"Min\" <= \"Max\")) OR (\"Type\" = 'Scale' AND \"Min\" IS NULL AND \"Max\" BETWEEN 2 AND 10 AND \"Max\" = TRUNC(\"Max\")) OR (\"Type\" IN ('Text', 'List', 'Date') AND \"Min\" IS NULL AND \"Max\" IS NULL)");
                    table.CheckConstraint("CK_form_fields_measure_basis", "\"MeasureBasis\" IS NULL OR \"Type\" = 'Number'");
                    table.CheckConstraint("CK_form_fields_measure_basis_values", "\"MeasureBasis\" IS NULL OR \"MeasureBasis\" IN ('Piece', 'Cu')");
                    table.CheckConstraint("CK_form_fields_measurement_count", "\"MeasurementCount\" BETWEEN 1 AND 100 AND (\"MeasurementCount\" = 1 OR \"Type\" = 'Number')");
                    table.CheckConstraint("CK_form_fields_specification", "(\"SpecificationId\" IS NULL AND \"SpecName\" IS NULL) OR (\"Type\" = 'Number' AND (\"SpecificationId\" IS NULL OR \"SpecName\" IS NULL))");
                    table.CheckConstraint("CK_form_fields_type", "\"Type\" IN ('Text', 'Number', 'List', 'Date', 'Scale')");
                    table.ForeignKey(
                        name: "FK_form_fields_dictionaries_DictionaryId",
                        column: x => x.DictionaryId,
                        principalSchema: "catalog",
                        principalTable: "dictionaries",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_form_fields_form_modules_ModuleId",
                        column: x => x.ModuleId,
                        principalSchema: "forms",
                        principalTable: "form_modules",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_form_fields_specifications_SpecificationId",
                        column: x => x.SpecificationId,
                        principalSchema: "catalog",
                        principalTable: "specifications",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_form_fields_DictionaryId",
                schema: "forms",
                table: "form_fields",
                column: "DictionaryId");

            migrationBuilder.CreateIndex(
                name: "IX_form_fields_ModuleId",
                schema: "forms",
                table: "form_fields",
                column: "ModuleId");

            migrationBuilder.CreateIndex(
                name: "IX_form_fields_SpecificationId",
                schema: "forms",
                table: "form_fields",
                column: "SpecificationId");

            migrationBuilder.CreateIndex(
                name: "IX_form_modules_TemplateId",
                schema: "forms",
                table: "form_modules",
                column: "TemplateId");

            migrationBuilder.CreateIndex(
                name: "IX_form_templates_CategoryId",
                schema: "forms",
                table: "form_templates",
                column: "CategoryId");

            migrationBuilder.CreateIndex(
                name: "IX_form_templates_global",
                schema: "forms",
                table: "form_templates",
                column: "InspectionTypeId",
                unique: true,
                filter: "\"Scope\" = 'Global' AND \"DeletedAt\" IS NULL");

            migrationBuilder.CreateIndex(
                name: "IX_form_templates_ProductId",
                schema: "forms",
                table: "form_templates",
                column: "ProductId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "form_fields",
                schema: "forms");

            migrationBuilder.DropTable(
                name: "form_modules",
                schema: "forms");

            migrationBuilder.DropTable(
                name: "form_templates",
                schema: "forms");
        }
    }
}
