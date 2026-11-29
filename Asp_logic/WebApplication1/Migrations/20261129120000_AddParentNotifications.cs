using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;
using WebApplication1.Data;

#nullable disable

namespace WebApplication1.Migrations;

[DbContext(typeof(ApplicationDbContext))]
[Migration("20261129120000_AddParentNotifications")]
public partial class AddParentNotifications : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "parent_notifications",
            columns: table => new
            {
                notification_id = table.Column<int>(type: "integer", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                parent_id = table.Column<string>(type: "character varying(450)", maxLength: 450, nullable: false),
                baby_id = table.Column<int>(type: "integer", nullable: false),
                healthcare_professional_id = table.Column<string>(type: "character varying(450)", maxLength: 450, nullable: false),
                message = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false),
                created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                read_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_parent_notifications", x => x.notification_id);
                table.ForeignKey("FK_parent_notifications_AspNetUsers_healthcare_professional_id", x => x.healthcare_professional_id, "AspNetUsers", "Id", onDelete: ReferentialAction.Cascade);
                table.ForeignKey("FK_parent_notifications_AspNetUsers_parent_id", x => x.parent_id, "AspNetUsers", "Id", onDelete: ReferentialAction.Cascade);
                table.ForeignKey("FK_parent_notifications_babies_baby_id", x => x.baby_id, "babies", "baby_id", onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateIndex(name: "IX_parent_notifications_baby_id", table: "parent_notifications", column: "baby_id");
        migrationBuilder.CreateIndex(name: "IX_parent_notifications_healthcare_professional_id", table: "parent_notifications", column: "healthcare_professional_id");
        migrationBuilder.CreateIndex(name: "IX_parent_notifications_parent_id_created_at", table: "parent_notifications", columns: new[] { "parent_id", "created_at" });
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(name: "parent_notifications");
    }
}
