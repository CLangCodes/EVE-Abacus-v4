using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace Infrastructure.Database.Migrations
{
    /// <inheritdoc />
    public partial class Orders1 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "blueprints",
                schema: "public",
                columns: table => new
                {
                    type_id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    activity = table.Column<int>(type: "integer", nullable: false),
                    time_span = table.Column<TimeSpan>(type: "interval", nullable: false),
                    material_efficiency = table.Column<long>(type: "bigint", nullable: false),
                    time_efficiency = table.Column<long>(type: "bigint", nullable: false),
                    group_id = table.Column<long>(type: "bigint", nullable: false),
                    type_name = table.Column<string>(type: "text", nullable: false),
                    description = table.Column<string>(type: "text", nullable: true),
                    mass = table.Column<double>(type: "double precision", nullable: true),
                    volume = table.Column<double>(type: "double precision", nullable: true),
                    capacity = table.Column<double>(type: "double precision", nullable: true),
                    portion_size = table.Column<int>(type: "integer", nullable: false),
                    faction_id = table.Column<long>(type: "bigint", nullable: true),
                    race_id = table.Column<byte>(type: "smallint", nullable: true),
                    base_price = table.Column<double>(type: "double precision", nullable: true),
                    published = table.Column<bool>(type: "boolean", nullable: false),
                    market_group_id = table.Column<long>(type: "bigint", nullable: true),
                    graphic_id = table.Column<long>(type: "bigint", nullable: true),
                    radius = table.Column<double>(type: "double precision", nullable: true),
                    icon_id = table.Column<long>(type: "bigint", nullable: true),
                    sound_id = table.Column<long>(type: "bigint", nullable: true),
                    meta_group_id = table.Column<long>(type: "bigint", nullable: true),
                    variationparent_type_id = table.Column<long>(type: "bigint", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_blueprints", x => x.type_id);
                });

            migrationBuilder.CreateTable(
                name: "orders",
                schema: "public",
                columns: table => new
                {
                    order_id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    batch_id = table.Column<long>(type: "bigint", nullable: false),
                    parent_order_id = table.Column<long>(type: "bigint", nullable: true),
                    blueprint_type_id = table.Column<long>(type: "bigint", nullable: false),
                    activity_id = table.Column<byte>(type: "smallint", nullable: false),
                    blueprint_name = table.Column<string>(type: "text", nullable: false),
                    product_type_id = table.Column<long>(type: "bigint", nullable: false),
                    product_name = table.Column<string>(type: "text", nullable: false),
                    copies = table.Column<int>(type: "integer", nullable: false),
                    runs = table.Column<int>(type: "integer", nullable: false),
                    produced_per_run = table.Column<int>(type: "integer", nullable: false),
                    material_efficiency = table.Column<int>(type: "integer", nullable: false),
                    time_efficiency = table.Column<int>(type: "integer", nullable: false),
                    parent_blueprint_type_id = table.Column<long>(type: "bigint", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_orders", x => x.order_id);
                    table.ForeignKey(
                        name: "fk_orders_orders_parent_order_id",
                        column: x => x.parent_order_id,
                        principalSchema: "public",
                        principalTable: "orders",
                        principalColumn: "order_id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "material",
                schema: "public",
                columns: table => new
                {
                    type_id = table.Column<long>(type: "bigint", nullable: false),
                    quantity = table.Column<int>(type: "integer", nullable: false),
                    activity = table.Column<int>(type: "integer", nullable: false),
                    group_id = table.Column<long>(type: "bigint", nullable: false),
                    type_name = table.Column<string>(type: "text", nullable: false),
                    description = table.Column<string>(type: "text", nullable: true),
                    mass = table.Column<double>(type: "double precision", nullable: true),
                    volume = table.Column<double>(type: "double precision", nullable: true),
                    capacity = table.Column<double>(type: "double precision", nullable: true),
                    portion_size = table.Column<int>(type: "integer", nullable: false),
                    faction_id = table.Column<long>(type: "bigint", nullable: true),
                    race_id = table.Column<byte>(type: "smallint", nullable: true),
                    base_price = table.Column<double>(type: "double precision", nullable: true),
                    published = table.Column<bool>(type: "boolean", nullable: false),
                    market_group_id = table.Column<long>(type: "bigint", nullable: true),
                    graphic_id = table.Column<long>(type: "bigint", nullable: true),
                    radius = table.Column<double>(type: "double precision", nullable: true),
                    icon_id = table.Column<long>(type: "bigint", nullable: true),
                    sound_id = table.Column<long>(type: "bigint", nullable: true),
                    meta_group_id = table.Column<long>(type: "bigint", nullable: true),
                    variationparent_type_id = table.Column<long>(type: "bigint", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_material", x => x.type_id);
                    table.ForeignKey(
                        name: "fk_material_blueprints_type_id",
                        column: x => x.type_id,
                        principalSchema: "public",
                        principalTable: "blueprints",
                        principalColumn: "type_id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "product",
                schema: "public",
                columns: table => new
                {
                    type_id = table.Column<long>(type: "bigint", nullable: false),
                    quantity_produced_per_run = table.Column<int>(type: "integer", nullable: false),
                    success_chance = table.Column<decimal>(type: "numeric", nullable: true),
                    blueprint_type_id = table.Column<long>(type: "bigint", nullable: false),
                    activity = table.Column<int>(type: "integer", nullable: false),
                    group_id = table.Column<long>(type: "bigint", nullable: false),
                    type_name = table.Column<string>(type: "text", nullable: false),
                    description = table.Column<string>(type: "text", nullable: true),
                    mass = table.Column<double>(type: "double precision", nullable: true),
                    volume = table.Column<double>(type: "double precision", nullable: true),
                    capacity = table.Column<double>(type: "double precision", nullable: true),
                    portion_size = table.Column<int>(type: "integer", nullable: false),
                    faction_id = table.Column<long>(type: "bigint", nullable: true),
                    race_id = table.Column<byte>(type: "smallint", nullable: true),
                    base_price = table.Column<double>(type: "double precision", nullable: true),
                    published = table.Column<bool>(type: "boolean", nullable: false),
                    market_group_id = table.Column<long>(type: "bigint", nullable: true),
                    graphic_id = table.Column<long>(type: "bigint", nullable: true),
                    radius = table.Column<double>(type: "double precision", nullable: true),
                    icon_id = table.Column<long>(type: "bigint", nullable: true),
                    sound_id = table.Column<long>(type: "bigint", nullable: true),
                    meta_group_id = table.Column<long>(type: "bigint", nullable: true),
                    variationparent_type_id = table.Column<long>(type: "bigint", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_product", x => x.type_id);
                    table.ForeignKey(
                        name: "fk_product_blueprints_type_id",
                        column: x => x.type_id,
                        principalSchema: "public",
                        principalTable: "blueprints",
                        principalColumn: "type_id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "ix_orders_parent_order_id",
                schema: "public",
                table: "orders",
                column: "parent_order_id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "material",
                schema: "public");

            migrationBuilder.DropTable(
                name: "orders",
                schema: "public");

            migrationBuilder.DropTable(
                name: "product",
                schema: "public");

            migrationBuilder.DropTable(
                name: "blueprints",
                schema: "public");
        }
    }
}
