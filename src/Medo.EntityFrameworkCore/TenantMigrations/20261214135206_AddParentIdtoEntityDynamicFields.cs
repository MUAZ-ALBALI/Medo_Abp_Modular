using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Medo.TenantMigrations;

/// <inheritdoc />
public partial class _20261214135206_AddParentIdtoEntityDynamicFields : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<Guid>(
            name: "ParentId",
            table: "EntityDynamicFieldModule_EntityDynamicField",
            type: "uuid",
            nullable: true);

        migrationBuilder.CreateIndex(
            name: "IX_EntityDynamicFieldModule_EntityDynamicField_ParentId",
            table: "EntityDynamicFieldModule_EntityDynamicField",
            column: "ParentId");

        migrationBuilder.AddForeignKey(
            name: "FK_EntityDynamicFieldModule_EntityDynamicField_EntityDynamicFi~",
            table: "EntityDynamicFieldModule_EntityDynamicField",
            column: "ParentId",
            principalTable: "EntityDynamicFieldModule_EntityDynamicField",
            principalColumn: "Id",
            onDelete: ReferentialAction.Cascade);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropForeignKey(
            name: "FK_EntityDynamicFieldModule_EntityDynamicField_EntityDynamicFi~",
            table: "EntityDynamicFieldModule_EntityDynamicField");

        migrationBuilder.DropIndex(
            name: "IX_EntityDynamicFieldModule_EntityDynamicField_ParentId",
            table: "EntityDynamicFieldModule_EntityDynamicField");

        migrationBuilder.DropColumn(
            name: "ParentId",
            table: "EntityDynamicFieldModule_EntityDynamicField");
    }
}
