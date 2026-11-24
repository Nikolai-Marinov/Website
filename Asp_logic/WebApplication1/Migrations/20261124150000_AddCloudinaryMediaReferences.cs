using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace WebApplication1.Migrations;

public partial class AddCloudinaryMediaReferences : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        foreach (var table in new[] { "symptom_report_files", "symptom_report_version_files", "treatment_report_files", "food_diary_files" })
        {
            migrationBuilder.AddColumn<string>(name: "storage_url", table: table, type: "character varying(2048)", maxLength: 2048, nullable: true);
            migrationBuilder.AddColumn<string>(name: "storage_public_id", table: table, type: "character varying(512)", maxLength: 512, nullable: true);
        }
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        foreach (var table in new[] { "symptom_report_files", "symptom_report_version_files", "treatment_report_files", "food_diary_files" })
        {
            migrationBuilder.DropColumn(name: "storage_url", table: table);
            migrationBuilder.DropColumn(name: "storage_public_id", table: table);
        }
    }
}
