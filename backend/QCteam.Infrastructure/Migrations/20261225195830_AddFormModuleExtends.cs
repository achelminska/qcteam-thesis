using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace QCteam.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddFormModuleExtends : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_form_modules_TemplateId",
                schema: "forms",
                table: "form_modules");

            migrationBuilder.AddColumn<Guid>(
                name: "ExtendsModuleId",
                schema: "forms",
                table: "form_modules",
                type: "uuid",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_form_modules_extends",
                schema: "forms",
                table: "form_modules",
                columns: new[] { "TemplateId", "ExtendsModuleId" },
                unique: true,
                filter: "\"ExtendsModuleId\" IS NOT NULL AND \"DeletedAt\" IS NULL");

            migrationBuilder.CreateIndex(
                name: "IX_form_modules_ExtendsModuleId",
                schema: "forms",
                table: "form_modules",
                column: "ExtendsModuleId");

            migrationBuilder.AddForeignKey(
                name: "FK_form_modules_form_modules_ExtendsModuleId",
                schema: "forms",
                table: "form_modules",
                column: "ExtendsModuleId",
                principalSchema: "forms",
                principalTable: "form_modules",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_form_modules_form_modules_ExtendsModuleId",
                schema: "forms",
                table: "form_modules");

            migrationBuilder.DropIndex(
                name: "IX_form_modules_extends",
                schema: "forms",
                table: "form_modules");

            migrationBuilder.DropIndex(
                name: "IX_form_modules_ExtendsModuleId",
                schema: "forms",
                table: "form_modules");

            migrationBuilder.DropColumn(
                name: "ExtendsModuleId",
                schema: "forms",
                table: "form_modules");

            migrationBuilder.CreateIndex(
                name: "IX_form_modules_TemplateId",
                schema: "forms",
                table: "form_modules",
                column: "TemplateId");
        }
    }
}
