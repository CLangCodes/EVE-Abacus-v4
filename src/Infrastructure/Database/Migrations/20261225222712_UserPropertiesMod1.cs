using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastructure.Database.Migrations;

/// <inheritdoc />
public partial class _20261225222712_UserPropertiesMod1 : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropColumn(
            name: "first_name",
            schema: "public",
            table: "ea_users");

        migrationBuilder.DropColumn(
            name: "last_name",
            schema: "public",
            table: "ea_users");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<string>(
            name: "first_name",
            schema: "public",
            table: "ea_users",
            type: "text",
            nullable: false,
            defaultValue: "");

        migrationBuilder.AddColumn<string>(
            name: "last_name",
            schema: "public",
            table: "ea_users",
            type: "text",
            nullable: false,
            defaultValue: "");
    }
}
