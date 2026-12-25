using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace QCteam.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddFormDefects : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "DefectAboveId",
                schema: "forms",
                table: "form_fields",
                type: "uuid",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "DefectBelowId",
                schema: "forms",
                table: "form_fields",
                type: "uuid",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "DefectMismatchId",
                schema: "forms",
                table: "form_fields",
                type: "uuid",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Key",
                schema: "forms",
                table: "form_fields",
                type: "character varying(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.CreateTable(
                name: "form_module_defects",
                schema: "forms",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    ModuleId = table.Column<Guid>(type: "uuid", nullable: false),
                    DefectTypeId = table.Column<Guid>(type: "uuid", nullable: false),
                    SortOrder = table.Column<int>(type: "integer", nullable: false),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    DeletedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_form_module_defects", x => x.Id);
                    table.ForeignKey(
                        name: "FK_form_module_defects_defect_types_DefectTypeId",
                        column: x => x.DefectTypeId,
                        principalSchema: "catalog",
                        principalTable: "defect_types",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_form_module_defects_form_modules_ModuleId",
                        column: x => x.ModuleId,
                        principalSchema: "forms",
                        principalTable: "form_modules",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_form_fields_DefectAboveId",
                schema: "forms",
                table: "form_fields",
                column: "DefectAboveId");

            migrationBuilder.CreateIndex(
                name: "IX_form_fields_DefectBelowId",
                schema: "forms",
                table: "form_fields",
                column: "DefectBelowId");

            migrationBuilder.CreateIndex(
                name: "IX_form_fields_DefectMismatchId",
                schema: "forms",
                table: "form_fields",
                column: "DefectMismatchId");

            migrationBuilder.AddCheckConstraint(
                name: "CK_form_fields_defect_mismatch",
                schema: "forms",
                table: "form_fields",
                sql: "\"DefectMismatchId\" IS NULL OR \"Type\" = 'List'");

            migrationBuilder.AddCheckConstraint(
                name: "CK_form_fields_defect_thresholds",
                schema: "forms",
                table: "form_fields",
                sql: "(\"DefectBelowId\" IS NULL AND \"DefectAboveId\" IS NULL) OR \"Type\" = 'Number'");

            migrationBuilder.CreateIndex(
                name: "IX_form_module_defects_DefectTypeId",
                schema: "forms",
                table: "form_module_defects",
                column: "DefectTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_form_module_defects_ModuleId_DefectTypeId",
                schema: "forms",
                table: "form_module_defects",
                columns: new[] { "ModuleId", "DefectTypeId" },
                unique: true,
                filter: "\"DeletedAt\" IS NULL");

            migrationBuilder.AddForeignKey(
                name: "FK_form_fields_defect_types_DefectAboveId",
                schema: "forms",
                table: "form_fields",
                column: "DefectAboveId",
                principalSchema: "catalog",
                principalTable: "defect_types",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_form_fields_defect_types_DefectBelowId",
                schema: "forms",
                table: "form_fields",
                column: "DefectBelowId",
                principalSchema: "catalog",
                principalTable: "defect_types",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_form_fields_defect_types_DefectMismatchId",
                schema: "forms",
                table: "form_fields",
                column: "DefectMismatchId",
                principalSchema: "catalog",
                principalTable: "defect_types",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_form_fields_defect_types_DefectAboveId",
                schema: "forms",
                table: "form_fields");

            migrationBuilder.DropForeignKey(
                name: "FK_form_fields_defect_types_DefectBelowId",
                schema: "forms",
                table: "form_fields");

            migrationBuilder.DropForeignKey(
                name: "FK_form_fields_defect_types_DefectMismatchId",
                schema: "forms",
                table: "form_fields");

            migrationBuilder.DropTable(
                name: "form_module_defects",
                schema: "forms");

            migrationBuilder.DropIndex(
                name: "IX_form_fields_DefectAboveId",
                schema: "forms",
                table: "form_fields");

            migrationBuilder.DropIndex(
                name: "IX_form_fields_DefectBelowId",
                schema: "forms",
                table: "form_fields");

            migrationBuilder.DropIndex(
                name: "IX_form_fields_DefectMismatchId",
                schema: "forms",
                table: "form_fields");

            migrationBuilder.DropCheckConstraint(
                name: "CK_form_fields_defect_mismatch",
                schema: "forms",
                table: "form_fields");

            migrationBuilder.DropCheckConstraint(
                name: "CK_form_fields_defect_thresholds",
                schema: "forms",
                table: "form_fields");

            migrationBuilder.DropColumn(
                name: "DefectAboveId",
                schema: "forms",
                table: "form_fields");

            migrationBuilder.DropColumn(
                name: "DefectBelowId",
                schema: "forms",
                table: "form_fields");

            migrationBuilder.DropColumn(
                name: "DefectMismatchId",
                schema: "forms",
                table: "form_fields");

            migrationBuilder.DropColumn(
                name: "Key",
                schema: "forms",
                table: "form_fields");
        }
    }
}
