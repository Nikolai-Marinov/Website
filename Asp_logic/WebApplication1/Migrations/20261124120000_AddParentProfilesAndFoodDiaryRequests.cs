using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace WebApplication1.Migrations;

public partial class AddParentProfilesAndFoodDiaryRequests : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "parent_profiles",
            columns: table => new
            {
                user_id = table.Column<string>(type: "character varying(450)", maxLength: 450, nullable: false),
                display_name = table.Column<string>(type: "character varying(120)", maxLength: 120, nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_parent_profiles", x => x.user_id);
                table.ForeignKey("FK_parent_profiles_AspNetUsers_user_id", x => x.user_id, "AspNetUsers", "Id", onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "food_diary_requests",
            columns: table => new
            {
                request_id = table.Column<int>(type: "integer", nullable: false).Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                baby_id = table.Column<int>(type: "integer", nullable: false),
                parent_id = table.Column<string>(type: "character varying(450)", maxLength: 450, nullable: false),
                healthcare_professional_id = table.Column<string>(type: "character varying(450)", maxLength: 450, nullable: false),
                requested_date = table.Column<DateOnly>(type: "date", nullable: false),
                message = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                status = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                requested_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                completed_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_food_diary_requests", x => x.request_id);
                table.ForeignKey("FK_food_diary_requests_babies_baby_id", x => x.baby_id, "babies", "baby_id", onDelete: ReferentialAction.Cascade);
                table.ForeignKey("FK_food_diary_requests_AspNetUsers_parent_id", x => x.parent_id, "AspNetUsers", "Id", onDelete: ReferentialAction.Cascade);
                table.ForeignKey("FK_food_diary_requests_AspNetUsers_healthcare_professional_id", x => x.healthcare_professional_id, "AspNetUsers", "Id", onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateIndex("IX_food_diary_requests_baby_id_requested_date_status", "food_diary_requests", new[] { "baby_id", "requested_date", "status" });
        migrationBuilder.CreateIndex("IX_food_diary_requests_parent_id", "food_diary_requests", "parent_id");
        migrationBuilder.CreateIndex("IX_food_diary_requests_healthcare_professional_id", "food_diary_requests", "healthcare_professional_id");
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable("food_diary_requests");
        migrationBuilder.DropTable("parent_profiles");
    }
}
