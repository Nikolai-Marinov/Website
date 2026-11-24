using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace WebApplication1.Migrations;

public partial class AddHealthcareAccessGrants : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "healthcare_access_grants",
            columns: table => new
            {
                grant_id = table.Column<int>(type: "integer", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                parent_id = table.Column<string>(type: "character varying(450)", maxLength: 450, nullable: false),
                healthcare_professional_id = table.Column<string>(type: "character varying(450)", maxLength: 450, nullable: false),
                granted_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_healthcare_access_grants", x => x.grant_id);
                table.ForeignKey("FK_healthcare_access_grants_AspNetUsers_parent_id", x => x.parent_id, "AspNetUsers", "Id", onDelete: ReferentialAction.Cascade);
                table.ForeignKey("FK_healthcare_access_grants_AspNetUsers_healthcare_professional_id", x => x.healthcare_professional_id, "AspNetUsers", "Id", onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateIndex("IX_healthcare_access_grants_parent_id_healthcare_professional_id", "healthcare_access_grants", new[] { "parent_id", "healthcare_professional_id" }, unique: true);
        migrationBuilder.CreateIndex("IX_healthcare_access_grants_healthcare_professional_id", "healthcare_access_grants", "healthcare_professional_id");
    }

    protected override void Down(MigrationBuilder migrationBuilder) => migrationBuilder.DropTable("healthcare_access_grants");
}
