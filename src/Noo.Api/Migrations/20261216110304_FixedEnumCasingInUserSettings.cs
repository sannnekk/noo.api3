using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Noo.Api.Migrations;

/// <inheritdoc />
public partial class _20261216110304_FixedEnumCasingInUserSettings : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AlterColumn<string>(
            name: "font_size",
            table: "user_settings",
            type: "ENUM('Small', 'Normal', 'Large')",
            nullable: true,
            collation: "utf8mb4_general_ci",
            oldClrType: typeof(string),
            oldType: "ENUM('small', 'normal', 'large')",
            oldNullable: true)
            .Annotation("MySql:CharSet", "utf8mb4")
            .OldAnnotation("MySql:CharSet", "utf8mb4")
            .OldAnnotation("Relational:Collation", "utf8mb4_general_ci");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AlterColumn<string>(
            name: "font_size",
            table: "user_settings",
            type: "ENUM('small', 'normal', 'large')",
            nullable: true,
            collation: "utf8mb4_general_ci",
            oldClrType: typeof(string),
            oldType: "ENUM('Small', 'Normal', 'Large')",
            oldNullable: true)
            .Annotation("MySql:CharSet", "utf8mb4")
            .OldAnnotation("MySql:CharSet", "utf8mb4")
            .OldAnnotation("Relational:Collation", "utf8mb4_general_ci");
    }
}
