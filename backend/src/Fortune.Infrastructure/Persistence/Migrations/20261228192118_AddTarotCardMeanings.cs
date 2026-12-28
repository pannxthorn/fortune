using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Fortune.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddTarotCardMeanings : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.EnsureSchema(
                name: "divination");

            migrationBuilder.CreateTable(
                name: "tarot_card_meanings",
                schema: "divination",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    card_code = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: false),
                    is_reversed = table.Column<bool>(type: "boolean", nullable: false),
                    text_th = table.Column<string>(type: "text", nullable: false),
                    text_en = table.Column<string>(type: "text", nullable: false),
                    source = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_tarot_card_meanings", x => x.id);
                });

            migrationBuilder.CreateIndex(
                name: "ix_tarot_card_meanings_card_code_is_reversed",
                schema: "divination",
                table: "tarot_card_meanings",
                columns: new[] { "card_code", "is_reversed" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "tarot_card_meanings",
                schema: "divination");
        }
    }
}
