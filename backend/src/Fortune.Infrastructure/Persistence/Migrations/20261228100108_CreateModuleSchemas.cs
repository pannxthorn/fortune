using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Fortune.Infrastructure.Persistence.Migrations
{
    /// <summary>
    /// Written by hand: EF Core only creates a schema together with its first table, and no module has
    /// tables yet. The names are typed here on purpose, so this migration never changes after it ships.
    /// </summary>
    public partial class CreateModuleSchemas : Migration
    {
        private static readonly string[] Schemas = ["divination", "membership", "billing", "notifications"];

        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            foreach (var schema in Schemas)
            {
                migrationBuilder.EnsureSchema(schema);
            }
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            foreach (var schema in Schemas)
            {
                migrationBuilder.DropSchema(schema);
            }
        }
    }
}
