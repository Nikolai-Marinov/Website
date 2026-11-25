using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace WebApplication1.Migrations;

public partial class SeedReferenceCatalog : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.Sql("""
            INSERT INTO public.symptom_types (symptom_type_id, name, description, is_mandatory, display_order, is_active, code) VALUES (1, 'Сополи', NULL, false, 1, true, '1') ON CONFLICT DO NOTHING;
            INSERT INTO public.symptom_types (symptom_type_id, name, description, is_mandatory, display_order, is_active, code) VALUES (2, 'Кашлица', NULL, false, 2, true, '2') ON CONFLICT DO NOTHING;
            INSERT INTO public.symptom_types (symptom_type_id, name, description, is_mandatory, display_order, is_active, code) VALUES (3, 'Температура', NULL, false, 3, true, '3') ON CONFLICT DO NOTHING;
            INSERT INTO public.symptom_types (symptom_type_id, name, description, is_mandatory, display_order, is_active, code) VALUES (4, 'Сън', NULL, false, 4, true, '4') ON CONFLICT DO NOTHING;
            INSERT INTO public.symptom_types (symptom_type_id, name, description, is_mandatory, display_order, is_active, code) VALUES (5, 'Изхождания', NULL, true, 5, true, '5') ON CONFLICT DO NOTHING;
            INSERT INTO public.symptom_types (symptom_type_id, name, description, is_mandatory, display_order, is_active, code) VALUES (6, 'Повръщане', NULL, false, 6, true, '6') ON CONFLICT DO NOTHING;
            INSERT INTO public.symptom_types (symptom_type_id, name, description, is_mandatory, display_order, is_active, code) VALUES (7, 'Настроение', NULL, true, 7, true, '7') ON CONFLICT DO NOTHING;
            INSERT INTO public.symptom_types (symptom_type_id, name, description, is_mandatory, display_order, is_active, code) VALUES (8, 'Обрив', NULL, false, 8, true, '8') ON CONFLICT DO NOTHING;
            INSERT INTO public.symptom_types (symptom_type_id, name, description, is_mandatory, display_order, is_active, code) VALUES (9, 'Уши', NULL, false, 9, true, '9') ON CONFLICT DO NOTHING;
            INSERT INTO public.symptom_types (symptom_type_id, name, description, is_mandatory, display_order, is_active, code) VALUES (10, 'Очи', NULL, false, 10, true, '10') ON CONFLICT DO NOTHING;
            INSERT INTO public.symptom_types (symptom_type_id, name, description, is_mandatory, display_order, is_active, code) VALUES (11, 'Кихане', NULL, false, 11, true, '11') ON CONFLICT DO NOTHING;
            INSERT INTO public.symptom_questions (question_id, symptom_type_id, question_text, answer_type, options, display_order, is_required) VALUES (2, 1, 'Цвят', 'dropdown', '{Бистър,Бял,Жълт,Зелен,Кафяв/Кървав}', 1, false) ON CONFLICT DO NOTHING;
            INSERT INTO public.symptom_questions (question_id, symptom_type_id, question_text, answer_type, options, display_order, is_required) VALUES (3, 1, 'Консистенция', 'dropdown', '{Воднист,Гъст,Лепкав}', 2, false) ON CONFLICT DO NOTHING;
            INSERT INTO public.symptom_questions (question_id, symptom_type_id, question_text, answer_type, options, display_order, is_required) VALUES (4, 1, 'Честота на издухване', 'text', '{}', 3, false) ON CONFLICT DO NOTHING;
            INSERT INTO public.symptom_questions (question_id, symptom_type_id, question_text, answer_type, options, display_order, is_required) VALUES (5, 1, 'Запушен нос', 'radio', '{Да,Не}', 4, false) ON CONFLICT DO NOTHING;
            INSERT INTO public.symptom_questions (question_id, symptom_type_id, question_text, answer_type, options, display_order, is_required) VALUES (6, 1, 'Бележки', 'text', '{}', 5, false) ON CONFLICT DO NOTHING;
            INSERT INTO public.symptom_questions (question_id, symptom_type_id, question_text, answer_type, options, display_order, is_required) VALUES (7, 2, 'Честота', 'text', '{}', 1, false) ON CONFLICT DO NOTHING;
            INSERT INTO public.symptom_questions (question_id, symptom_type_id, question_text, answer_type, options, display_order, is_required) VALUES (8, 2, 'Вид', 'dropdown', '{Суха,Влажна,Лаеща}', 2, false) ON CONFLICT DO NOTHING;
            INSERT INTO public.symptom_questions (question_id, symptom_type_id, question_text, answer_type, options, display_order, is_required) VALUES (9, 2, 'Със храчки', 'radio', '{Да,Не}', 3, false) ON CONFLICT DO NOTHING;
            INSERT INTO public.symptom_questions (question_id, symptom_type_id, question_text, answer_type, options, display_order, is_required) VALUES (10, 2, 'Цвят на храчките', 'dropdown', '{Бистър,Бял,Жълт,Зелен}', 4, false) ON CONFLICT DO NOTHING;
            INSERT INTO public.symptom_questions (question_id, symptom_type_id, question_text, answer_type, options, display_order, is_required) VALUES (11, 2, 'Кашлица в пристъпи', 'radio', '{Да,Не}', 5, false) ON CONFLICT DO NOTHING;
            INSERT INTO public.symptom_questions (question_id, symptom_type_id, question_text, answer_type, options, display_order, is_required) VALUES (12, 2, 'Условия (легнал/движение)', 'text', '{}', 6, false) ON CONFLICT DO NOTHING;
            INSERT INTO public.symptom_questions (question_id, symptom_type_id, question_text, answer_type, options, display_order, is_required) VALUES (13, 2, 'Има ли киселини', 'radio', '{Да,Не}', 7, false) ON CONFLICT DO NOTHING;
            INSERT INTO public.symptom_questions (question_id, symptom_type_id, question_text, answer_type, options, display_order, is_required) VALUES (14, 2, 'Бележки', 'text', '{}', 8, false) ON CONFLICT DO NOTHING;
            INSERT INTO public.symptom_questions (question_id, symptom_type_id, question_text, answer_type, options, display_order, is_required) VALUES (15, 3, 'Стойност (°C)', 'text', '{}', 1, false) ON CONFLICT DO NOTHING;
            INSERT INTO public.symptom_questions (question_id, symptom_type_id, question_text, answer_type, options, display_order, is_required) VALUES (16, 3, 'Добавяне на час', 'text', '{}', 2, false) ON CONFLICT DO NOTHING;
            INSERT INTO public.symptom_questions (question_id, symptom_type_id, question_text, answer_type, options, display_order, is_required) VALUES (17, 3, 'Настроение', 'dropdown', '{Добра,Отпаднал,Раздразнител}', 3, false) ON CONFLICT DO NOTHING;
            INSERT INTO public.symptom_questions (question_id, symptom_type_id, question_text, answer_type, options, display_order, is_required) VALUES (18, 3, 'Червени бузи', 'radio', '{Да,Не}', 4, false) ON CONFLICT DO NOTHING;
            INSERT INTO public.symptom_questions (question_id, symptom_type_id, question_text, answer_type, options, display_order, is_required) VALUES (19, 3, 'Поглед', 'dropdown', '{Нормален,Стъклен,Мътен}', 5, false) ON CONFLICT DO NOTHING;
            INSERT INTO public.symptom_questions (question_id, symptom_type_id, question_text, answer_type, options, display_order, is_required) VALUES (20, 3, 'Червени устни', 'radio', '{Да,Не}', 6, false) ON CONFLICT DO NOTHING;
            INSERT INTO public.symptom_questions (question_id, symptom_type_id, question_text, answer_type, options, display_order, is_required) VALUES (21, 3, 'Бележки', 'text', '{}', 7, false) ON CONFLICT DO NOTHING;
            INSERT INTO public.symptom_questions (question_id, symptom_type_id, question_text, answer_type, options, display_order, is_required) VALUES (22, 4, 'Събуждане', 'radio', '{Да,Не}', 1, false) ON CONFLICT DO NOTHING;
            INSERT INTO public.symptom_questions (question_id, symptom_type_id, question_text, answer_type, options, display_order, is_required) VALUES (23, 4, 'Брой събуждания', 'text', '{}', 2, false) ON CONFLICT DO NOTHING;
            INSERT INTO public.symptom_questions (question_id, symptom_type_id, question_text, answer_type, options, display_order, is_required) VALUES (24, 4, 'Поведение при събуждане', 'text', '{}', 3, false) ON CONFLICT DO NOTHING;
            INSERT INTO public.symptom_questions (question_id, symptom_type_id, question_text, answer_type, options, display_order, is_required) VALUES (25, 4, 'Интервали на сън', 'text', '{}', 4, false) ON CONFLICT DO NOTHING;
            INSERT INTO public.symptom_questions (question_id, symptom_type_id, question_text, answer_type, options, display_order, is_required) VALUES (26, 4, 'Бълнуване / Въртене', 'text', '{}', 5, false) ON CONFLICT DO NOTHING;
            INSERT INTO public.symptom_questions (question_id, symptom_type_id, question_text, answer_type, options, display_order, is_required) VALUES (27, 4, 'Бележки', 'text', '{}', 6, false) ON CONFLICT DO NOTHING;
            INSERT INTO public.symptom_questions (question_id, symptom_type_id, question_text, answer_type, options, display_order, is_required) VALUES (28, 5, 'Честота', 'text', '{}', 1, false) ON CONFLICT DO NOTHING;
            INSERT INTO public.symptom_questions (question_id, symptom_type_id, question_text, answer_type, options, display_order, is_required) VALUES (29, 5, 'Консистенция', 'dropdown', '{Нормално,Твърдо,Рядко/Воднисто,Кашаво}', 2, false) ON CONFLICT DO NOTHING;
            INSERT INTO public.symptom_questions (question_id, symptom_type_id, question_text, answer_type, options, display_order, is_required) VALUES (30, 5, 'Цвят', 'dropdown', '{Кафяв,Жълт,Зелен,Черен,"С кръв"}', 3, false) ON CONFLICT DO NOTHING;
            INSERT INTO public.symptom_questions (question_id, symptom_type_id, question_text, answer_type, options, display_order, is_required) VALUES (31, 5, 'Болки', 'radio', '{Да,Не}', 4, false) ON CONFLICT DO NOTHING;
            INSERT INTO public.symptom_questions (question_id, symptom_type_id, question_text, answer_type, options, display_order, is_required) VALUES (32, 5, 'Напъни', 'radio', '{Да,Не}', 5, false) ON CONFLICT DO NOTHING;
            INSERT INTO public.symptom_questions (question_id, symptom_type_id, question_text, answer_type, options, display_order, is_required) VALUES (33, 5, 'Бележки', 'text', '{}', 6, false) ON CONFLICT DO NOTHING;
            INSERT INTO public.symptom_questions (question_id, symptom_type_id, question_text, answer_type, options, display_order, is_required) VALUES (34, 6, 'Да/Не', 'radio', '{Да,Не}', 1, false) ON CONFLICT DO NOTHING;
            INSERT INTO public.symptom_questions (question_id, symptom_type_id, question_text, answer_type, options, display_order, is_required) VALUES (35, 6, 'Честота', 'text', '{}', 2, false) ON CONFLICT DO NOTHING;
            INSERT INTO public.symptom_questions (question_id, symptom_type_id, question_text, answer_type, options, display_order, is_required) VALUES (36, 6, 'Консистенция', 'text', '{}', 3, false) ON CONFLICT DO NOTHING;
            INSERT INTO public.symptom_questions (question_id, symptom_type_id, question_text, answer_type, options, display_order, is_required) VALUES (37, 6, 'Обилно', 'radio', '{Да,Не}', 4, false) ON CONFLICT DO NOTHING;
            INSERT INTO public.symptom_questions (question_id, symptom_type_id, question_text, answer_type, options, display_order, is_required) VALUES (38, 6, 'Повдигане', 'radio', '{Да,Не}', 5, false) ON CONFLICT DO NOTHING;
            INSERT INTO public.symptom_questions (question_id, symptom_type_id, question_text, answer_type, options, display_order, is_required) VALUES (39, 6, 'Бележки', 'text', '{}', 6, false) ON CONFLICT DO NOTHING;
            INSERT INTO public.symptom_questions (question_id, symptom_type_id, question_text, answer_type, options, display_order, is_required) VALUES (40, 7, 'Състояние', 'dropdown', '{Весело,Игриво,Отпаднало,Мрънкащо}', 1, false) ON CONFLICT DO NOTHING;
            INSERT INTO public.symptom_questions (question_id, symptom_type_id, question_text, answer_type, options, display_order, is_required) VALUES (41, 7, 'Апетит', 'dropdown', '{Нормален,Намален,Липсва}', 2, false) ON CONFLICT DO NOTHING;
            INSERT INTO public.symptom_questions (question_id, symptom_type_id, question_text, answer_type, options, display_order, is_required) VALUES (42, 7, 'Гукане / Мрънкане', 'text', '{}', 3, false) ON CONFLICT DO NOTHING;
            INSERT INTO public.symptom_questions (question_id, symptom_type_id, question_text, answer_type, options, display_order, is_required) VALUES (43, 7, 'Раздразнителност', 'radio', '{Да,Не}', 4, false) ON CONFLICT DO NOTHING;
            INSERT INTO public.symptom_questions (question_id, symptom_type_id, question_text, answer_type, options, display_order, is_required) VALUES (44, 7, 'Промяна в настроението', 'text', '{}', 5, false) ON CONFLICT DO NOTHING;
            INSERT INTO public.symptom_questions (question_id, symptom_type_id, question_text, answer_type, options, display_order, is_required) VALUES (45, 7, 'Бележки', 'text', '{}', 6, false) ON CONFLICT DO NOTHING;
            INSERT INTO public.symptom_questions (question_id, symptom_type_id, question_text, answer_type, options, display_order, is_required) VALUES (46, 8, 'Зачервяване', 'radio', '{Да,Не}', 1, false) ON CONFLICT DO NOTHING;
            INSERT INTO public.symptom_questions (question_id, symptom_type_id, question_text, answer_type, options, display_order, is_required) VALUES (47, 8, 'Суха/Груба кожа', 'radio', '{Да,Не}', 2, false) ON CONFLICT DO NOTHING;
            INSERT INTO public.symptom_questions (question_id, symptom_type_id, question_text, answer_type, options, display_order, is_required) VALUES (48, 8, 'Вид на обрива', 'text', '{}', 3, false) ON CONFLICT DO NOTHING;
            INSERT INTO public.symptom_questions (question_id, symptom_type_id, question_text, answer_type, options, display_order, is_required) VALUES (49, 8, 'Местоположение', 'text', '{}', 4, false) ON CONFLICT DO NOTHING;
            INSERT INTO public.symptom_questions (question_id, symptom_type_id, question_text, answer_type, options, display_order, is_required) VALUES (50, 8, 'Сърбеж', 'radio', '{Да,Не}', 5, false) ON CONFLICT DO NOTHING;
            INSERT INTO public.symptom_questions (question_id, symptom_type_id, question_text, answer_type, options, display_order, is_required) VALUES (51, 8, 'Болки', 'radio', '{Да,Не}', 6, false) ON CONFLICT DO NOTHING;
            INSERT INTO public.symptom_questions (question_id, symptom_type_id, question_text, answer_type, options, display_order, is_required) VALUES (52, 8, 'Бележки', 'text', '{}', 7, false) ON CONFLICT DO NOTHING;
            INSERT INTO public.symptom_questions (question_id, symptom_type_id, question_text, answer_type, options, display_order, is_required) VALUES (53, 9, 'Болка', 'radio', '{Ляво,Дясно,Двете,Не}', 1, false) ON CONFLICT DO NOTHING;
            INSERT INTO public.symptom_questions (question_id, symptom_type_id, question_text, answer_type, options, display_order, is_required) VALUES (54, 9, 'Зачервяване', 'radio', '{Да,Не}', 2, false) ON CONFLICT DO NOTHING;
            INSERT INTO public.symptom_questions (question_id, symptom_type_id, question_text, answer_type, options, display_order, is_required) VALUES (55, 9, 'Секрет', 'radio', '{Да,Не}', 3, false) ON CONFLICT DO NOTHING;
            INSERT INTO public.symptom_questions (question_id, symptom_type_id, question_text, answer_type, options, display_order, is_required) VALUES (56, 9, 'Бележки', 'text', '{}', 4, false) ON CONFLICT DO NOTHING;
            INSERT INTO public.symptom_questions (question_id, symptom_type_id, question_text, answer_type, options, display_order, is_required) VALUES (57, 10, 'Зачервяване', 'radio', '{Ляво,Дясно,Двете,Не}', 1, false) ON CONFLICT DO NOTHING;
            INSERT INTO public.symptom_questions (question_id, symptom_type_id, question_text, answer_type, options, display_order, is_required) VALUES (58, 10, 'Секрет', 'radio', '{Да,Не}', 2, false) ON CONFLICT DO NOTHING;
            INSERT INTO public.symptom_questions (question_id, symptom_type_id, question_text, answer_type, options, display_order, is_required) VALUES (59, 10, 'Сърбеж', 'radio', '{Да,Не}', 3, false) ON CONFLICT DO NOTHING;
            INSERT INTO public.symptom_questions (question_id, symptom_type_id, question_text, answer_type, options, display_order, is_required) VALUES (60, 10, 'Оток', 'radio', '{Да,Не}', 4, false) ON CONFLICT DO NOTHING;
            INSERT INTO public.symptom_questions (question_id, symptom_type_id, question_text, answer_type, options, display_order, is_required) VALUES (61, 10, 'Бележки', 'text', '{}', 5, false) ON CONFLICT DO NOTHING;
            INSERT INTO public.symptom_questions (question_id, symptom_type_id, question_text, answer_type, options, display_order, is_required) VALUES (62, 11, 'Честота', 'text', '{}', 1, false) ON CONFLICT DO NOTHING;
            INSERT INTO public.symptom_questions (question_id, symptom_type_id, question_text, answer_type, options, display_order, is_required) VALUES (63, 11, 'Със секрет', 'radio', '{Да,Не}', 2, false) ON CONFLICT DO NOTHING;
            INSERT INTO public.symptom_questions (question_id, symptom_type_id, question_text, answer_type, options, display_order, is_required) VALUES (64, 11, 'Бележки', 'text', '{}', 3, false) ON CONFLICT DO NOTHING;
            INSERT INTO public.symptom_questions (question_id, symptom_type_id, question_text, answer_type, options, display_order, is_required) VALUES (65, 9, 'Честота', 'dropdown', '{Еднократно,Периодично,"Няколко пъти дневно",Постоянно,"Не мога да преценя"}', 5, false) ON CONFLICT DO NOTHING;
            INSERT INTO public.treatment_types (treatment_type_id, name, display_order, is_active) VALUES (1, 'Добавки', 1, true) ON CONFLICT DO NOTHING;
            INSERT INTO public.treatment_types (treatment_type_id, name, display_order, is_active) VALUES (2, 'Билкови тинктури', 2, true) ON CONFLICT DO NOTHING;
            INSERT INTO public.treatment_types (treatment_type_id, name, display_order, is_active) VALUES (3, 'Етерични масла', 3, true) ON CONFLICT DO NOTHING;
            INSERT INTO public.treatment_types (treatment_type_id, name, display_order, is_active) VALUES (4, 'Хомеопатия', 4, true) ON CONFLICT DO NOTHING;
            INSERT INTO public.treatment_types (treatment_type_id, name, display_order, is_active) VALUES (5, 'ХДТ', 5, true) ON CONFLICT DO NOTHING;
            INSERT INTO public.treatment_types (treatment_type_id, name, display_order, is_active) VALUES (6, 'Бабини рецепти', 6, true) ON CONFLICT DO NOTHING;
            INSERT INTO public.treatment_types (treatment_type_id, name, display_order, is_active) VALUES (7, 'Капки за нос', 7, true) ON CONFLICT DO NOTHING;
            INSERT INTO public.treatment_types (treatment_type_id, name, display_order, is_active) VALUES (8, 'Други', 8, true) ON CONFLICT DO NOTHING;
            INSERT INTO public.treatment_questions (question_id, treatment_type_id, question_text, answer_type, options, display_order, is_required) VALUES (1, NULL, 'Реакция', 'multi', '{Зачервяване,Подуване,Обрив,Болка}', 1, false) ON CONFLICT DO NOTHING;
            INSERT INTO public.treatment_questions (question_id, treatment_type_id, question_text, answer_type, options, display_order, is_required) VALUES (2, NULL, 'Снимка', 'file', '{}', 2, false) ON CONFLICT DO NOTHING;
            INSERT INTO public.treatment_questions (question_id, treatment_type_id, question_text, answer_type, options, display_order, is_required) VALUES (3, NULL, 'Клип', 'file', '{}', 3, false) ON CONFLICT DO NOTHING;
            INSERT INTO public.treatment_questions (question_id, treatment_type_id, question_text, answer_type, options, display_order, is_required) VALUES (4, NULL, 'Бележки', 'text', '{}', 4, false) ON CONFLICT DO NOTHING;
            INSERT INTO public.treatment_questions (question_id, treatment_type_id, question_text, answer_type, options, display_order, is_required) VALUES (5, 1, 'Добавки', 'multi', '{СЦО,Колаген,Афи,"Зелена ехинацея",Бифидус,Ацидофилус,Ензими,"Вит D",Бери}', 1, false) ON CONFLICT DO NOTHING;
            INSERT INTO public.treatment_questions (question_id, treatment_type_id, question_text, answer_type, options, display_order, is_required) VALUES (6, 1, 'Количество', 'text', '{}', 2, false) ON CONFLICT DO NOTHING;
            INSERT INTO public.treatment_questions (question_id, treatment_type_id, question_text, answer_type, options, display_order, is_required) VALUES (7, 1, 'Време на приема', 'multi', '{Сутрин,Обяд,Вечер}', 3, false) ON CONFLICT DO NOTHING;
            INSERT INTO public.treatment_questions (question_id, treatment_type_id, question_text, answer_type, options, display_order, is_required) VALUES (8, 2, 'Тинктура', 'dropdown', '{Ломбисор,"Баба Билкарка"}', 1, false) ON CONFLICT DO NOTHING;
            INSERT INTO public.treatment_questions (question_id, treatment_type_id, question_text, answer_type, options, display_order, is_required) VALUES (9, 2, 'Количество', 'text', '{}', 2, false) ON CONFLICT DO NOTHING;
            INSERT INTO public.treatment_questions (question_id, treatment_type_id, question_text, answer_type, options, display_order, is_required) VALUES (10, 2, 'Честота', 'text', '{}', 3, false) ON CONFLICT DO NOTHING;
            INSERT INTO public.treatment_questions (question_id, treatment_type_id, question_text, answer_type, options, display_order, is_required) VALUES (11, 3, 'Готова смес', 'dropdown', '{"Смес 1","Смес 2","Смес 3","Смес 4"}', 1, false) ON CONFLICT DO NOTHING;
            INSERT INTO public.treatment_questions (question_id, treatment_type_id, question_text, answer_type, options, display_order, is_required) VALUES (12, 3, 'Приложение', 'dropdown', '{Дифузьор,"Върху кожата",Инхалация}', 2, false) ON CONFLICT DO NOTHING;
            INSERT INTO public.treatment_questions (question_id, treatment_type_id, question_text, answer_type, options, display_order, is_required) VALUES (13, 3, 'Количество', 'text', '{}', 3, false) ON CONFLICT DO NOTHING;
            INSERT INTO public.treatment_questions (question_id, treatment_type_id, question_text, answer_type, options, display_order, is_required) VALUES (14, 3, 'Честота', 'text', '{}', 4, false) ON CONFLICT DO NOTHING;
            INSERT INTO public.treatment_questions (question_id, treatment_type_id, question_text, answer_type, options, display_order, is_required) VALUES (15, 4, 'Лекарство', 'text', '{}', 1, false) ON CONFLICT DO NOTHING;
            INSERT INTO public.treatment_questions (question_id, treatment_type_id, question_text, answer_type, options, display_order, is_required) VALUES (16, 4, 'Потенция', 'text', '{}', 2, false) ON CONFLICT DO NOTHING;
            INSERT INTO public.treatment_questions (question_id, treatment_type_id, question_text, answer_type, options, display_order, is_required) VALUES (17, 4, 'Честота', 'text', '{}', 3, false) ON CONFLICT DO NOTHING;
            INSERT INTO public.treatment_questions (question_id, treatment_type_id, question_text, answer_type, options, display_order, is_required) VALUES (18, 5, 'Вид', 'text', '{}', 1, false) ON CONFLICT DO NOTHING;
            INSERT INTO public.treatment_questions (question_id, treatment_type_id, question_text, answer_type, options, display_order, is_required) VALUES (19, 5, 'Доза', 'text', '{}', 2, false) ON CONFLICT DO NOTHING;
            INSERT INTO public.treatment_questions (question_id, treatment_type_id, question_text, answer_type, options, display_order, is_required) VALUES (20, 5, 'Време на приема', 'multi', '{Сутрин,Обяд,Вечер}', 3, false) ON CONFLICT DO NOTHING;
            INSERT INTO public.treatment_questions (question_id, treatment_type_id, question_text, answer_type, options, display_order, is_required) VALUES (21, 6, 'Какво е приложено', 'multi', '{"Мед и масло","Мазане на краката","Затопляне на уши","Топло на чело","Компрес на гърло","Компрес на гърди"}', 1, false) ON CONFLICT DO NOTHING;
            INSERT INTO public.treatment_questions (question_id, treatment_type_id, question_text, answer_type, options, display_order, is_required) VALUES (22, 7, 'Капки (име)', 'text', '{}', 1, false) ON CONFLICT DO NOTHING;
            INSERT INTO public.treatment_questions (question_id, treatment_type_id, question_text, answer_type, options, display_order, is_required) VALUES (23, 7, 'Брой капки', 'text', '{}', 2, false) ON CONFLICT DO NOTHING;
            INSERT INTO public.treatment_questions (question_id, treatment_type_id, question_text, answer_type, options, display_order, is_required) VALUES (24, 7, 'Промивка с', 'dropdown', '{"Физиологичен разтвор",Лайка,Сода,"Без промивка"}', 3, false) ON CONFLICT DO NOTHING;
            INSERT INTO public.treatment_questions (question_id, treatment_type_id, question_text, answer_type, options, display_order, is_required) VALUES (25, 7, 'Честота', 'text', '{}', 4, false) ON CONFLICT DO NOTHING;
            INSERT INTO public.treatment_questions (question_id, treatment_type_id, question_text, answer_type, options, display_order, is_required) VALUES (26, 8, 'Име на лекарството', 'text', '{}', 1, false) ON CONFLICT DO NOTHING;
            INSERT INTO public.treatment_questions (question_id, treatment_type_id, question_text, answer_type, options, display_order, is_required) VALUES (27, 8, 'Вид', 'dropdown', '{Сироп,Таблетки,Капки,Спрей,Мехлем,Свещички,Друго}', 2, false) ON CONFLICT DO NOTHING;
            INSERT INTO public.treatment_questions (question_id, treatment_type_id, question_text, answer_type, options, display_order, is_required) VALUES (28, 8, 'Количество', 'text', '{}', 3, false) ON CONFLICT DO NOTHING;
            INSERT INTO public.treatment_questions (question_id, treatment_type_id, question_text, answer_type, options, display_order, is_required) VALUES (29, 8, 'Честота', 'text', '{}', 4, false) ON CONFLICT DO NOTHING;
            INSERT INTO public.treatments (treatment_id, treatment_type_id, name, description, is_active, display_order) VALUES (1, 1, 'Добавки', NULL, true, 1) ON CONFLICT DO NOTHING;
            INSERT INTO public.treatments (treatment_id, treatment_type_id, name, description, is_active, display_order) VALUES (2, 2, 'Билкови тинктури', NULL, true, 2) ON CONFLICT DO NOTHING;
            INSERT INTO public.treatments (treatment_id, treatment_type_id, name, description, is_active, display_order) VALUES (3, 3, 'Етерични масла', NULL, true, 3) ON CONFLICT DO NOTHING;
            INSERT INTO public.treatments (treatment_id, treatment_type_id, name, description, is_active, display_order) VALUES (4, 4, 'Хомеопатия', NULL, true, 4) ON CONFLICT DO NOTHING;
            INSERT INTO public.treatments (treatment_id, treatment_type_id, name, description, is_active, display_order) VALUES (5, 5, 'ХДТ', NULL, true, 5) ON CONFLICT DO NOTHING;
            INSERT INTO public.treatments (treatment_id, treatment_type_id, name, description, is_active, display_order) VALUES (6, 6, 'Бабини рецепти', NULL, true, 6) ON CONFLICT DO NOTHING;
            INSERT INTO public.treatments (treatment_id, treatment_type_id, name, description, is_active, display_order) VALUES (7, 7, 'Капки за нос', NULL, true, 7) ON CONFLICT DO NOTHING;
            INSERT INTO public.treatments (treatment_id, treatment_type_id, name, description, is_active, display_order) VALUES (8, 8, 'Други', NULL, true, 8) ON CONFLICT DO NOTHING;
            SELECT setval(pg_get_serial_sequence('public.symptom_types', 'symptom_type_id'), GREATEST((SELECT COALESCE(MAX(symptom_type_id), 1) FROM public.symptom_types), 1), true);
            SELECT setval(pg_get_serial_sequence('public.symptom_questions', 'question_id'), GREATEST((SELECT COALESCE(MAX(question_id), 1) FROM public.symptom_questions), 1), true);
            SELECT setval(pg_get_serial_sequence('public.treatment_types', 'treatment_type_id'), GREATEST((SELECT COALESCE(MAX(treatment_type_id), 1) FROM public.treatment_types), 1), true);
            SELECT setval(pg_get_serial_sequence('public.treatments', 'treatment_id'), GREATEST((SELECT COALESCE(MAX(treatment_id), 1) FROM public.treatments), 1), true);
            SELECT setval(pg_get_serial_sequence('public.treatment_questions', 'question_id'), GREATEST((SELECT COALESCE(MAX(question_id), 1) FROM public.treatment_questions), 1), true);
            """);
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        // Keep the built-in lookup catalog available when rolling back schema changes.
    }
}
