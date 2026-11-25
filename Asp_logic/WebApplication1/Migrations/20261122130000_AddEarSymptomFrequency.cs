using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace WebApplication1.Migrations;

public partial class AddEarSymptomFrequency : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.Sql("""
            INSERT INTO symptom_questions
                (question_id, symptom_type_id, question_text, answer_type, options, display_order, is_required)
            SELECT
                65, 9, 'Честота', 'dropdown',
                ARRAY['Еднократно', 'Периодично', 'Няколко пъти дневно', 'Постоянно', 'Не мога да преценя']::text[],
                5, FALSE
            WHERE EXISTS (SELECT 1 FROM symptom_types WHERE symptom_type_id = 9)
            ON CONFLICT (question_id) DO NOTHING;
            SELECT setval(pg_get_serial_sequence('symptom_questions', 'question_id'),
                          GREATEST((SELECT MAX(question_id) FROM symptom_questions), 1));
            """);
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.Sql("""
            DELETE FROM symptom_questions
            WHERE symptom_type_id = 9
              AND question_text = 'Честота'
              AND answer_type = 'dropdown'
              AND options = ARRAY['Еднократно', 'Периодично', 'Няколко пъти дневно', 'Постоянно', 'Не мога да преценя']::text[];
            """);
    }
}
