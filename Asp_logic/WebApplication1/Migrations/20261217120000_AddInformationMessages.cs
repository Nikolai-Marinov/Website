using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;
using WebApplication1.Data;

#nullable disable

namespace WebApplication1.Migrations;

[DbContext(typeof(ApplicationDbContext))]
[Migration("20261217120000_AddInformationMessages")]
public partial class AddInformationMessages : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "information_messages",
            columns: table => new
            {
                message_id = table.Column<int>(type: "integer", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                title = table.Column<string>(type: "character varying(160)", maxLength: 160, nullable: true),
                message = table.Column<string>(type: "character varying(5000)", maxLength: 5000, nullable: false),
                author_id = table.Column<string>(type: "character varying(450)", maxLength: 450, nullable: false),
                author_name = table.Column<string>(type: "character varying(180)", maxLength: 180, nullable: false),
                author_role = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: false),
                created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
            },
            constraints: table => table.PrimaryKey("PK_information_messages", x => x.message_id));

        migrationBuilder.CreateIndex(
            name: "IX_information_messages_created_at",
            table: "information_messages",
            column: "created_at");
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(name: "information_messages");
    }
}
