using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Medo.TenantMigrations;

/// <inheritdoc />
public partial class _20261202105103_addTranslationsToBook : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<string>(
            name: "Translations",
            table: "App_Books",
            type: "jsonb",
            nullable: true);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropColumn(
            name: "Translations",
            table: "App_Books");
    }
}
