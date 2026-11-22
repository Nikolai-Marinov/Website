using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace WebApplication1.Migrations;

public partial class AddFoodDiary : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "food_diary_entries",
            columns: table => new
            {
                entry_id = table.Column<int>(type: "integer", nullable: false).Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                baby_id = table.Column<int>(type: "integer", nullable: false),
                entry_date = table.Column<DateOnly>(type: "date", nullable: false),
                meal_time = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                meal_type = table.Column<string>(type: "character varying(60)", maxLength: 60, nullable: false),
                food_name = table.Column<string>(type: "character varying(300)", maxLength: 300, nullable: false),
                portion = table.Column<string>(type: "character varying(120)", maxLength: 120, nullable: true),
                amount_eaten = table.Column<string>(type: "character varying(60)", maxLength: 60, nullable: true),
                is_new_food = table.Column<bool>(type: "boolean", nullable: false),
                reaction = table.Column<string>(type: "character varying(60)", maxLength: 60, nullable: true),
                symptoms = table.Column<string>(type: "text", nullable: true),
                notes = table.Column<string>(type: "text", nullable: true),
                recorded_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_food_diary_entries", x => x.entry_id);
                table.ForeignKey("FK_food_diary_entries_babies_baby_id", x => x.baby_id, "babies", "baby_id", onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "food_diary_files",
            columns: table => new
            {
                file_id = table.Column<int>(type: "integer", nullable: false).Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                entry_id = table.Column<int>(type: "integer", nullable: false),
                file_name = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false),
                stored_file_name = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false),
                content_type = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                file_size = table.Column<long>(type: "bigint", nullable: false),
                uploaded_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_food_diary_files", x => x.file_id);
                table.ForeignKey("FK_food_diary_files_food_diary_entries_entry_id", x => x.entry_id, "food_diary_entries", "entry_id", onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateIndex("IX_food_diary_entries_baby_id_entry_date", "food_diary_entries", new[] { "baby_id", "entry_date" });
        migrationBuilder.CreateIndex("IX_food_diary_files_entry_id", "food_diary_files", "entry_id");
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable("food_diary_files");
        migrationBuilder.DropTable("food_diary_entries");
    }
}
