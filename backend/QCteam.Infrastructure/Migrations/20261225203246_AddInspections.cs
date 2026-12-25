using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace QCteam.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddInspections : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.EnsureSchema(
                name: "inspections");

            migrationBuilder.CreateTable(
                name: "inspections",
                schema: "inspections",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    InspectionTypeId = table.Column<Guid>(type: "uuid", nullable: false),
                    ProductId = table.Column<Guid>(type: "uuid", nullable: false),
                    ControllerId = table.Column<Guid>(type: "uuid", nullable: false),
                    Status = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: false),
                    Result = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: true),
                    StartedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    CompletedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    PurchaseOrder = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    Comment = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: true),
                    IsReference = table.Column<bool>(type: "boolean", nullable: false),
                    SampleTu = table.Column<int>(type: "integer", nullable: true),
                    SampleCusPerTu = table.Column<int>(type: "integer", nullable: true),
                    SamplePiecesPerCu = table.Column<int>(type: "integer", nullable: true),
                    SampleWeightPerCu = table.Column<decimal>(type: "numeric(10,3)", precision: 10, scale: 3, nullable: true),
                    FinishReason = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true),
                    MissingRequired = table.Column<string>(type: "jsonb", nullable: false),
                    TemplateSnapshot = table.Column<string>(type: "jsonb", nullable: false),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    DeletedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_inspections", x => x.Id);
                    table.CheckConstraint("CK_inspections_completed", "(\"Status\" = 'Completed') = (\"Result\" IS NOT NULL AND \"CompletedAt\" IS NOT NULL)");
                    table.CheckConstraint("CK_inspections_result", "\"Result\" IS NULL OR \"Result\" IN ('Accepted', 'Rejected')");
                    table.CheckConstraint("CK_inspections_status", "\"Status\" IN ('Draft', 'Completed', 'Cancelled')");
                    table.ForeignKey(
                        name: "FK_inspections_inspection_types_InspectionTypeId",
                        column: x => x.InspectionTypeId,
                        principalSchema: "forms",
                        principalTable: "inspection_types",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_inspections_products_ProductId",
                        column: x => x.ProductId,
                        principalSchema: "catalog",
                        principalTable: "products",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_inspections_users_ControllerId",
                        column: x => x.ControllerId,
                        principalSchema: "identity",
                        principalTable: "users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "inspection_answers",
                schema: "inspections",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    InspectionId = table.Column<Guid>(type: "uuid", nullable: false),
                    FieldId = table.Column<Guid>(type: "uuid", nullable: false),
                    ValueText = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: true),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    DeletedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_inspection_answers", x => x.Id);
                    table.ForeignKey(
                        name: "FK_inspection_answers_inspections_InspectionId",
                        column: x => x.InspectionId,
                        principalSchema: "inspections",
                        principalTable: "inspections",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "inspection_remarks",
                schema: "inspections",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    InspectionId = table.Column<Guid>(type: "uuid", nullable: false),
                    DefectTypeId = table.Column<Guid>(type: "uuid", nullable: false),
                    FieldId = table.Column<Guid>(type: "uuid", nullable: true),
                    Mode = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    RawValue = table.Column<decimal>(type: "numeric(12,3)", precision: 12, scale: 3, nullable: false),
                    IsAuto = table.Column<bool>(type: "boolean", nullable: false),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    DeletedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_inspection_remarks", x => x.Id);
                    table.CheckConstraint("CK_inspection_remarks_mode", "\"Mode\" IN ('PieceCount', 'DirectWeight', 'WholeUnitCount', 'Presence')");
                    table.ForeignKey(
                        name: "FK_inspection_remarks_defect_types_DefectTypeId",
                        column: x => x.DefectTypeId,
                        principalSchema: "catalog",
                        principalTable: "defect_types",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_inspection_remarks_inspections_InspectionId",
                        column: x => x.InspectionId,
                        principalSchema: "inspections",
                        principalTable: "inspections",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "inspection_measurements",
                schema: "inspections",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    AnswerId = table.Column<Guid>(type: "uuid", nullable: false),
                    SeriesIndex = table.Column<int>(type: "integer", nullable: false),
                    Value = table.Column<decimal>(type: "numeric(12,3)", precision: 12, scale: 3, nullable: false),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    DeletedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_inspection_measurements", x => x.Id);
                    table.ForeignKey(
                        name: "FK_inspection_measurements_inspection_answers_AnswerId",
                        column: x => x.AnswerId,
                        principalSchema: "inspections",
                        principalTable: "inspection_answers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_inspection_answers_InspectionId_FieldId",
                schema: "inspections",
                table: "inspection_answers",
                columns: new[] { "InspectionId", "FieldId" },
                unique: true,
                filter: "\"DeletedAt\" IS NULL");

            migrationBuilder.CreateIndex(
                name: "IX_inspection_measurements_AnswerId_SeriesIndex",
                schema: "inspections",
                table: "inspection_measurements",
                columns: new[] { "AnswerId", "SeriesIndex" },
                unique: true,
                filter: "\"DeletedAt\" IS NULL");

            migrationBuilder.CreateIndex(
                name: "IX_inspection_remarks_DefectTypeId",
                schema: "inspections",
                table: "inspection_remarks",
                column: "DefectTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_inspection_remarks_InspectionId",
                schema: "inspections",
                table: "inspection_remarks",
                column: "InspectionId");

            migrationBuilder.CreateIndex(
                name: "IX_inspections_ControllerId",
                schema: "inspections",
                table: "inspections",
                column: "ControllerId");

            migrationBuilder.CreateIndex(
                name: "IX_inspections_InspectionTypeId",
                schema: "inspections",
                table: "inspections",
                column: "InspectionTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_inspections_ProductId_StartedAt",
                schema: "inspections",
                table: "inspections",
                columns: new[] { "ProductId", "StartedAt" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "inspection_measurements",
                schema: "inspections");

            migrationBuilder.DropTable(
                name: "inspection_remarks",
                schema: "inspections");

            migrationBuilder.DropTable(
                name: "inspection_answers",
                schema: "inspections");

            migrationBuilder.DropTable(
                name: "inspections",
                schema: "inspections");
        }
    }
}
