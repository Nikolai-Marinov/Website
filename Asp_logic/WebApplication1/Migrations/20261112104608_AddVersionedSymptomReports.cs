using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace WebApplication1.Migrations
{
    /// <inheritdoc />
    public partial class AddVersionedSymptomReports : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "symptom_reports",
                columns: table => new
                {
                    report_id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    baby_id = table.Column<int>(type: "integer", nullable: false),
                    report_date = table.Column<DateOnly>(type: "date", nullable: false),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_symptom_reports", x => x.report_id);
                    table.ForeignKey(
                        name: "FK_symptom_reports_babies_baby_id",
                        column: x => x.baby_id,
                        principalTable: "babies",
                        principalColumn: "baby_id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "symptom_report_versions",
                columns: table => new
                {
                    version_id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    report_id = table.Column<int>(type: "integer", nullable: false),
                    version_number = table.Column<int>(type: "integer", nullable: false),
                    saved_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_symptom_report_versions", x => x.version_id);
                    table.ForeignKey(
                        name: "FK_symptom_report_versions_symptom_reports_report_id",
                        column: x => x.report_id,
                        principalTable: "symptom_reports",
                        principalColumn: "report_id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "symptom_report_version_symptoms",
                columns: table => new
                {
                    version_symptom_id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    version_id = table.Column<int>(type: "integer", nullable: false),
                    symptom_type_id = table.Column<int>(type: "integer", nullable: false),
                    description = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_symptom_report_version_symptoms", x => x.version_symptom_id);
                    table.ForeignKey(
                        name: "FK_symptom_report_version_symptoms_symptom_report_versions_ver~",
                        column: x => x.version_id,
                        principalTable: "symptom_report_versions",
                        principalColumn: "version_id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_symptom_report_version_symptoms_symptom_types_symptom_type_~",
                        column: x => x.symptom_type_id,
                        principalTable: "symptom_types",
                        principalColumn: "symptom_type_id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "symptom_report_version_answers",
                columns: table => new
                {
                    version_answer_id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    version_symptom_id = table.Column<int>(type: "integer", nullable: false),
                    question_id = table.Column<int>(type: "integer", nullable: false),
                    answer_value = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_symptom_report_version_answers", x => x.version_answer_id);
                    table.ForeignKey(
                        name: "FK_symptom_report_version_answers_symptom_questions_question_id",
                        column: x => x.question_id,
                        principalTable: "symptom_questions",
                        principalColumn: "question_id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_symptom_report_version_answers_symptom_report_version_sympt~",
                        column: x => x.version_symptom_id,
                        principalTable: "symptom_report_version_symptoms",
                        principalColumn: "version_symptom_id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_symptom_report_version_answers_question_id",
                table: "symptom_report_version_answers",
                column: "question_id");

            migrationBuilder.CreateIndex(
                name: "IX_symptom_report_version_answers_version_symptom_id",
                table: "symptom_report_version_answers",
                column: "version_symptom_id");

            migrationBuilder.CreateIndex(
                name: "IX_symptom_report_version_symptoms_symptom_type_id",
                table: "symptom_report_version_symptoms",
                column: "symptom_type_id");

            migrationBuilder.CreateIndex(
                name: "IX_symptom_report_version_symptoms_version_id",
                table: "symptom_report_version_symptoms",
                column: "version_id");

            migrationBuilder.CreateIndex(
                name: "IX_symptom_report_versions_report_id_version_number",
                table: "symptom_report_versions",
                columns: new[] { "report_id", "version_number" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_symptom_reports_baby_id_report_date",
                table: "symptom_reports",
                columns: new[] { "baby_id", "report_date" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "symptom_report_version_answers");

            migrationBuilder.DropTable(
                name: "symptom_report_version_symptoms");

            migrationBuilder.DropTable(
                name: "symptom_report_versions");

            migrationBuilder.DropTable(
                name: "symptom_reports");
        }
    }
}
