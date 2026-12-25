using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace QCteam.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddSystemFieldTypes : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropCheckConstraint(
                name: "CK_form_fields_limits",
                schema: "forms",
                table: "form_fields");

            migrationBuilder.DropCheckConstraint(
                name: "CK_form_fields_type",
                schema: "forms",
                table: "form_fields");

            migrationBuilder.AlterColumn<string>(
                name: "Type",
                schema: "forms",
                table: "form_fields",
                type: "character varying(20)",
                maxLength: 20,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "character varying(10)",
                oldMaxLength: 10);

            migrationBuilder.AddCheckConstraint(
                name: "CK_form_fields_limits",
                schema: "forms",
                table: "form_fields",
                sql: "(\"Type\" = 'Number' AND (\"Min\" IS NULL OR \"Max\" IS NULL OR \"Min\" <= \"Max\")) OR (\"Type\" = 'Scale' AND \"Min\" IS NULL AND \"Max\" BETWEEN 2 AND 10 AND \"Max\" = TRUNC(\"Max\")) OR (\"Type\" NOT IN ('Number', 'Scale') AND \"Min\" IS NULL AND \"Max\" IS NULL)");

            migrationBuilder.AddCheckConstraint(
                name: "CK_form_fields_system_photos",
                schema: "forms",
                table: "form_fields",
                sql: "\"Type\" IN ('Text', 'Number', 'List', 'Date', 'Scale') OR \"AllowPhotos\" = FALSE");

            migrationBuilder.AddCheckConstraint(
                name: "CK_form_fields_type",
                schema: "forms",
                table: "form_fields",
                sql: "\"Type\" IN ('Text', 'Number', 'List', 'Date', 'Scale', 'ProductInfo', 'Escalate', 'Supplier', 'Variety', 'DateCode', 'SampleSize', 'Pallet', 'Photos')");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropCheckConstraint(
                name: "CK_form_fields_limits",
                schema: "forms",
                table: "form_fields");

            migrationBuilder.DropCheckConstraint(
                name: "CK_form_fields_system_photos",
                schema: "forms",
                table: "form_fields");

            migrationBuilder.DropCheckConstraint(
                name: "CK_form_fields_type",
                schema: "forms",
                table: "form_fields");

            migrationBuilder.AlterColumn<string>(
                name: "Type",
                schema: "forms",
                table: "form_fields",
                type: "character varying(10)",
                maxLength: 10,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "character varying(20)",
                oldMaxLength: 20);

            migrationBuilder.AddCheckConstraint(
                name: "CK_form_fields_limits",
                schema: "forms",
                table: "form_fields",
                sql: "(\"Type\" = 'Number' AND (\"Min\" IS NULL OR \"Max\" IS NULL OR \"Min\" <= \"Max\")) OR (\"Type\" = 'Scale' AND \"Min\" IS NULL AND \"Max\" BETWEEN 2 AND 10 AND \"Max\" = TRUNC(\"Max\")) OR (\"Type\" IN ('Text', 'List', 'Date') AND \"Min\" IS NULL AND \"Max\" IS NULL)");

            migrationBuilder.AddCheckConstraint(
                name: "CK_form_fields_type",
                schema: "forms",
                table: "form_fields",
                sql: "\"Type\" IN ('Text', 'Number', 'List', 'Date', 'Scale')");
        }
    }
}
