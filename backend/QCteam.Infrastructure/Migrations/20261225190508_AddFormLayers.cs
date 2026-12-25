using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace QCteam.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddFormLayers : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "CopiedAt",
                schema: "forms",
                table: "form_templates",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "CopiedFromTemplateId",
                schema: "forms",
                table: "form_templates",
                type: "uuid",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Overrides",
                schema: "forms",
                table: "form_templates",
                type: "jsonb",
                nullable: false,
                defaultValueSql: "'{\"Hidden\":[],\"Fields\":{},\"Tolerances\":[]}'");

            migrationBuilder.CreateIndex(
                name: "IX_form_templates_category",
                schema: "forms",
                table: "form_templates",
                columns: new[] { "InspectionTypeId", "CategoryId" },
                unique: true,
                filter: "\"Scope\" = 'Category' AND \"DeletedAt\" IS NULL");

            migrationBuilder.CreateIndex(
                name: "IX_form_templates_CopiedFromTemplateId",
                schema: "forms",
                table: "form_templates",
                column: "CopiedFromTemplateId");

            migrationBuilder.CreateIndex(
                name: "IX_form_templates_product",
                schema: "forms",
                table: "form_templates",
                columns: new[] { "InspectionTypeId", "ProductId" },
                unique: true,
                filter: "\"Scope\" = 'Product' AND \"DeletedAt\" IS NULL");

            migrationBuilder.AddCheckConstraint(
                name: "CK_form_templates_copied",
                schema: "forms",
                table: "form_templates",
                sql: "(\"CopiedFromTemplateId\" IS NULL) = (\"CopiedAt\" IS NULL)");

            migrationBuilder.AddForeignKey(
                name: "FK_form_templates_form_templates_CopiedFromTemplateId",
                schema: "forms",
                table: "form_templates",
                column: "CopiedFromTemplateId",
                principalSchema: "forms",
                principalTable: "form_templates",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_form_templates_form_templates_CopiedFromTemplateId",
                schema: "forms",
                table: "form_templates");

            migrationBuilder.DropIndex(
                name: "IX_form_templates_category",
                schema: "forms",
                table: "form_templates");

            migrationBuilder.DropIndex(
                name: "IX_form_templates_CopiedFromTemplateId",
                schema: "forms",
                table: "form_templates");

            migrationBuilder.DropIndex(
                name: "IX_form_templates_product",
                schema: "forms",
                table: "form_templates");

            migrationBuilder.DropCheckConstraint(
                name: "CK_form_templates_copied",
                schema: "forms",
                table: "form_templates");

            migrationBuilder.DropColumn(
                name: "CopiedAt",
                schema: "forms",
                table: "form_templates");

            migrationBuilder.DropColumn(
                name: "CopiedFromTemplateId",
                schema: "forms",
                table: "form_templates");

            migrationBuilder.DropColumn(
                name: "Overrides",
                schema: "forms",
                table: "form_templates");
        }
    }
}
