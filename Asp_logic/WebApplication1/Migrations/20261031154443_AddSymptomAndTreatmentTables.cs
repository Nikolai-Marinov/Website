using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace WebApplication1.Migrations
{
    /// <inheritdoc />
    public partial class AddSymptomAndTreatmentTables : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "symptom_type_id",
                table: "symptoms",
                type: "integer",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "symptom_report_files",
                columns: table => new
                {
                    file_id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    symptom_id = table.Column<int>(type: "integer", nullable: false),
                    file_name = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false),
                    stored_file_name = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false),
                    content_type = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    file_size = table.Column<long>(type: "bigint", nullable: false),
                    uploaded_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_symptom_report_files", x => x.file_id);
                    table.ForeignKey(
                        name: "FK_symptom_report_files_symptoms_symptom_id",
                        column: x => x.symptom_id,
                        principalTable: "symptoms",
                        principalColumn: "symptom_id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "symptom_types",
                columns: table => new
                {
                    symptom_type_id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    description = table.Column<string>(type: "text", nullable: true),
                    is_mandatory = table.Column<bool>(type: "boolean", nullable: false),
                    display_order = table.Column<int>(type: "integer", nullable: false),
                    is_active = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_symptom_types", x => x.symptom_type_id);
                });

            migrationBuilder.CreateTable(
                name: "treatment_types",
                columns: table => new
                {
                    treatment_type_id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    display_order = table.Column<int>(type: "integer", nullable: false),
                    is_active = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_treatment_types", x => x.treatment_type_id);
                });

            migrationBuilder.CreateTable(
                name: "symptom_questions",
                columns: table => new
                {
                    question_id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    symptom_type_id = table.Column<int>(type: "integer", nullable: false),
                    question_text = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    answer_type = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    options = table.Column<string[]>(type: "text[]", nullable: false),
                    display_order = table.Column<int>(type: "integer", nullable: false),
                    is_required = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_symptom_questions", x => x.question_id);
                    table.ForeignKey(
                        name: "FK_symptom_questions_symptom_types_symptom_type_id",
                        column: x => x.symptom_type_id,
                        principalTable: "symptom_types",
                        principalColumn: "symptom_type_id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "treatment_questions",
                columns: table => new
                {
                    question_id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    treatment_type_id = table.Column<int>(type: "integer", nullable: true),
                    question_text = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    answer_type = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    options = table.Column<string[]>(type: "text[]", nullable: false),
                    display_order = table.Column<int>(type: "integer", nullable: false),
                    is_required = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_treatment_questions", x => x.question_id);
                    table.ForeignKey(
                        name: "FK_treatment_questions_treatment_types_treatment_type_id",
                        column: x => x.treatment_type_id,
                        principalTable: "treatment_types",
                        principalColumn: "treatment_type_id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "treatments",
                columns: table => new
                {
                    treatment_id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    treatment_type_id = table.Column<int>(type: "integer", nullable: false),
                    name = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false),
                    description = table.Column<string>(type: "text", nullable: true),
                    is_active = table.Column<bool>(type: "boolean", nullable: false),
                    display_order = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_treatments", x => x.treatment_id);
                    table.ForeignKey(
                        name: "FK_treatments_treatment_types_treatment_type_id",
                        column: x => x.treatment_type_id,
                        principalTable: "treatment_types",
                        principalColumn: "treatment_type_id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "symptom_answers",
                columns: table => new
                {
                    answer_id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    symptom_id = table.Column<int>(type: "integer", nullable: false),
                    question_id = table.Column<int>(type: "integer", nullable: false),
                    answer_value = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_symptom_answers", x => x.answer_id);
                    table.ForeignKey(
                        name: "FK_symptom_answers_symptom_questions_question_id",
                        column: x => x.question_id,
                        principalTable: "symptom_questions",
                        principalColumn: "question_id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_symptom_answers_symptoms_symptom_id",
                        column: x => x.symptom_id,
                        principalTable: "symptoms",
                        principalColumn: "symptom_id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "treatment_reports",
                columns: table => new
                {
                    treatment_report_id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    baby_id = table.Column<int>(type: "integer", nullable: false),
                    treatment_id = table.Column<int>(type: "integer", nullable: false),
                    recorded_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_treatment_reports", x => x.treatment_report_id);
                    table.ForeignKey(
                        name: "FK_treatment_reports_babies_baby_id",
                        column: x => x.baby_id,
                        principalTable: "babies",
                        principalColumn: "baby_id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_treatment_reports_treatments_treatment_id",
                        column: x => x.treatment_id,
                        principalTable: "treatments",
                        principalColumn: "treatment_id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "treatment_answers",
                columns: table => new
                {
                    answer_id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    treatment_report_id = table.Column<int>(type: "integer", nullable: false),
                    question_id = table.Column<int>(type: "integer", nullable: false),
                    answer_value = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_treatment_answers", x => x.answer_id);
                    table.ForeignKey(
                        name: "FK_treatment_answers_treatment_questions_question_id",
                        column: x => x.question_id,
                        principalTable: "treatment_questions",
                        principalColumn: "question_id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_treatment_answers_treatment_reports_treatment_report_id",
                        column: x => x.treatment_report_id,
                        principalTable: "treatment_reports",
                        principalColumn: "treatment_report_id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "treatment_report_files",
                columns: table => new
                {
                    file_id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    treatment_report_id = table.Column<int>(type: "integer", nullable: false),
                    file_name = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false),
                    stored_file_name = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false),
                    content_type = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    file_size = table.Column<long>(type: "bigint", nullable: false),
                    uploaded_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_treatment_report_files", x => x.file_id);
                    table.ForeignKey(
                        name: "FK_treatment_report_files_treatment_reports_treatment_report_id",
                        column: x => x.treatment_report_id,
                        principalTable: "treatment_reports",
                        principalColumn: "treatment_report_id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_symptoms_symptom_type_id",
                table: "symptoms",
                column: "symptom_type_id");

            migrationBuilder.CreateIndex(
                name: "IX_symptom_answers_question_id",
                table: "symptom_answers",
                column: "question_id");

            migrationBuilder.CreateIndex(
                name: "IX_symptom_answers_symptom_id",
                table: "symptom_answers",
                column: "symptom_id");

            migrationBuilder.CreateIndex(
                name: "IX_symptom_questions_symptom_type_id",
                table: "symptom_questions",
                column: "symptom_type_id");

            migrationBuilder.CreateIndex(
                name: "IX_symptom_report_files_symptom_id",
                table: "symptom_report_files",
                column: "symptom_id");

            migrationBuilder.CreateIndex(
                name: "IX_treatment_answers_question_id",
                table: "treatment_answers",
                column: "question_id");

            migrationBuilder.CreateIndex(
                name: "IX_treatment_answers_treatment_report_id",
                table: "treatment_answers",
                column: "treatment_report_id");

            migrationBuilder.CreateIndex(
                name: "IX_treatment_questions_treatment_type_id",
                table: "treatment_questions",
                column: "treatment_type_id");

            migrationBuilder.CreateIndex(
                name: "IX_treatment_report_files_treatment_report_id",
                table: "treatment_report_files",
                column: "treatment_report_id");

            migrationBuilder.CreateIndex(
                name: "IX_treatment_reports_baby_id",
                table: "treatment_reports",
                column: "baby_id");

            migrationBuilder.CreateIndex(
                name: "IX_treatment_reports_treatment_id",
                table: "treatment_reports",
                column: "treatment_id");

            migrationBuilder.CreateIndex(
                name: "IX_treatments_treatment_type_id",
                table: "treatments",
                column: "treatment_type_id");

            migrationBuilder.AddForeignKey(
                name: "FK_symptoms_symptom_types_symptom_type_id",
                table: "symptoms",
                column: "symptom_type_id",
                principalTable: "symptom_types",
                principalColumn: "symptom_type_id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_symptoms_symptom_types_symptom_type_id",
                table: "symptoms");

            migrationBuilder.DropTable(
                name: "symptom_answers");

            migrationBuilder.DropTable(
                name: "symptom_report_files");

            migrationBuilder.DropTable(
                name: "treatment_answers");

            migrationBuilder.DropTable(
                name: "treatment_report_files");

            migrationBuilder.DropTable(
                name: "symptom_questions");

            migrationBuilder.DropTable(
                name: "treatment_questions");

            migrationBuilder.DropTable(
                name: "treatment_reports");

            migrationBuilder.DropTable(
                name: "symptom_types");

            migrationBuilder.DropTable(
                name: "treatments");

            migrationBuilder.DropTable(
                name: "treatment_types");

            migrationBuilder.DropIndex(
                name: "IX_symptoms_symptom_type_id",
                table: "symptoms");

            migrationBuilder.DropColumn(
                name: "symptom_type_id",
                table: "symptoms");
        }
    }
}
