using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace QCteam.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddInspectionPalletsAndPhotos : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "inspection_pallets",
                schema: "inspections",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    InspectionId = table.Column<Guid>(type: "uuid", nullable: false),
                    PalletNumber = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    DeletedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_inspection_pallets", x => x.Id);
                    table.ForeignKey(
                        name: "FK_inspection_pallets_inspections_InspectionId",
                        column: x => x.InspectionId,
                        principalSchema: "inspections",
                        principalTable: "inspections",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "inspection_photos",
                schema: "inspections",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    InspectionId = table.Column<Guid>(type: "uuid", nullable: false),
                    RemarkId = table.Column<Guid>(type: "uuid", nullable: true),
                    FieldId = table.Column<Guid>(type: "uuid", nullable: false),
                    FileKey = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false),
                    ThumbKey = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false),
                    TakenAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    DeletedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_inspection_photos", x => x.Id);
                    table.ForeignKey(
                        name: "FK_inspection_photos_inspection_remarks_RemarkId",
                        column: x => x.RemarkId,
                        principalSchema: "inspections",
                        principalTable: "inspection_remarks",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_inspection_photos_inspections_InspectionId",
                        column: x => x.InspectionId,
                        principalSchema: "inspections",
                        principalTable: "inspections",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_inspection_pallets_InspectionId_PalletNumber",
                schema: "inspections",
                table: "inspection_pallets",
                columns: new[] { "InspectionId", "PalletNumber" },
                unique: true,
                filter: "\"DeletedAt\" IS NULL");

            migrationBuilder.CreateIndex(
                name: "IX_inspection_pallets_PalletNumber",
                schema: "inspections",
                table: "inspection_pallets",
                column: "PalletNumber");

            migrationBuilder.CreateIndex(
                name: "IX_inspection_photos_InspectionId",
                schema: "inspections",
                table: "inspection_photos",
                column: "InspectionId");

            migrationBuilder.CreateIndex(
                name: "IX_inspection_photos_RemarkId",
                schema: "inspections",
                table: "inspection_photos",
                column: "RemarkId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "inspection_pallets",
                schema: "inspections");

            migrationBuilder.DropTable(
                name: "inspection_photos",
                schema: "inspections");
        }
    }
}
