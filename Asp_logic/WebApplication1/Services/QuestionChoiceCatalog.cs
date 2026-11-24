namespace WebApplication1.Services;

public sealed record QuestionChoices(string AnswerType, string[] Options, string? QuestionText = null);

/// <summary>
/// Choice lists for questions that previously relied on free-form typing.
/// These describe observations and what a parent reports; they do not prescribe treatment.
/// </summary>
public static class QuestionChoiceCatalog
{
    private static readonly string[] Frequency =
    [
        "1 път",
        "2–3 пъти",
        "4–5 пъти",
        "6 или повече пъти",
        "Не мога да преценя"
    ];
    private static readonly string[] TreatmentFrequency =
    [
        "Еднократно",
        "1 път дневно",
        "2 пъти дневно",
        "3 пъти дневно",
        "При необходимост (според указанията)",
        "Друга индивидуална схема"
    ];
    private static readonly string[] Quantity =
    [
        "Според предписанието на лекаря",
        "Според указанията на опаковката",
        "Индивидуално указано количество",
        "Не е посочено"
    ];

    private static readonly Dictionary<int, QuestionChoices> SymptomChoices = new()
    {
        [4] = Dropdown(Frequency),
        [7] = Dropdown(Frequency),
        [12] = Multi(["През нощта", "В легнало положение", "При движение", "След хранене", "При физическа активност", "Без установена връзка"]),
        [15] = Dropdown(Enumerable.Range(350, 71).Select(value => $"{value / 10m:0.0}").ToArray()),
        [16] = Radio(["Сутрин", "На обяд", "Следобед", "Вечер", "През нощта"] , "Кога е измерена температурата?"),
        [23] = Dropdown(["Няма", "1 път", "2–3 пъти", "4–5 пъти", "6 или повече пъти"]),
        [24] = Dropdown(["Спокойно", "Плаче", "Трудно се успокоява", "Събужда се за кратко", "Друго поведение"]),
        [25] = Dropdown(["Под 1 час", "1–2 часа", "2–4 часа", "Над 4 часа", "Не е проследено"]),
        [26] = Multi(["Бълнува", "Върти се", "Често сменя позата", "Неспокоен сън", "Не се наблюдава"]),
        [28] = Dropdown(Frequency),
        [35] = Dropdown(["Само веднъж", "2–3 пъти", "4–5 пъти", "6 или повече пъти", "Не мога да преценя"]),
        [36] = Dropdown(["Течност", "Храна", "Слуз", "Жлъчка", "Не мога да преценя"]),
        [42] = Multi(["Търси гушкане", "Успокоява се при гушкане", "Мрънка", "Плаче", "Обичайно поведение"], "Гушкане / мрънкане"),
        [44] = Multi(["По-спокойно", "По-раздразнително", "По-уморено", "По-игриво", "Без промяна"]),
        [48] = Dropdown(["Петна", "Пъпки", "Мехурчета", "Суха/лющеща се кожа", "Друг вид"]),
        [49] = Multi(["Лице", "Скалп", "Шия", "Гърди", "Корем", "Гръб", "Ръце", "Крака", "Длан/ходило", "Друго място"]),
        [65] = Dropdown(["Еднократно", "Периодично", "Няколко пъти дневно", "Постоянно", "Не мога да преценя"]),
        [62] = Dropdown(Frequency),
    };

    private static readonly Dictionary<int, QuestionChoices> TreatmentQuestionChoices = new()
    {
        [6] = Dropdown(Quantity),
        [9] = Dropdown(Quantity),
        [10] = Dropdown(TreatmentFrequency),
        [13] = Dropdown(Quantity),
        [14] = Dropdown(TreatmentFrequency),
        [15] = Dropdown(["Предписано от лекар", "Препоръчано от медицински специалист", "Не е приложено"] , "Лекарство – основание за употреба"),
        [16] = Dropdown(["6CH", "9CH", "15CH", "30CH", "200CH", "Друга потенция по указание на специалист", "Не е посочена"]),
        [17] = Dropdown(TreatmentFrequency),
        [18] = Dropdown(["Капки", "Спрей", "Масло", "Крем/мехлем", "Друго", "Не е посочено"]),
        [19] = Dropdown(Quantity),
        [22] = Dropdown(["Физиологичен разтвор", "Морска вода", "Лекарствени капки по предписание", "Не е приложено"] , "Препарат за капки"),
        [23] = Dropdown(Enumerable.Range(1, 10).Select(value => value.ToString()).Append("Повече от 10").ToArray()),
        [25] = Dropdown(TreatmentFrequency),
        [26] = Dropdown(["Предписано от лекар", "Препоръчано от медицински специалист", "Не е приложено"] , "Лекарство – основание за употреба"),
        [28] = Dropdown(Quantity),
        [29] = Dropdown(TreatmentFrequency)
    };

    public static QuestionChoices? ForSymptom(int questionId) => SymptomChoices.GetValueOrDefault(questionId);
    public static QuestionChoices? ForTreatment(int questionId) => TreatmentQuestionChoices.GetValueOrDefault(questionId);

    public static bool IsValidAnswer(
        int questionId,
        bool isTreatment,
        string answerType,
        string[] configuredOptions,
        string? answer)
    {
        if (string.IsNullOrWhiteSpace(answer)) return true;
        var choices = isTreatment ? ForTreatment(questionId) : ForSymptom(questionId);
        var type = choices?.AnswerType ?? answerType;
        var options = choices?.Options ?? configuredOptions;
        if (type is "dropdown" or "radio") return options.Contains(answer);
        if (type == "multi")
        {
            var values = answer.Split(", ", StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
            return values.Length > 0 && values.Distinct().Count() == values.Length && values.All(options.Contains);
        }
        return true;
    }

    private static QuestionChoices Dropdown(string[] options, string? questionText = null) => new("dropdown", options, questionText);
    private static QuestionChoices Radio(string[] options, string? questionText = null) => new("radio", options, questionText);
    private static QuestionChoices Multi(string[] options, string? questionText = null) => new("multi", options, questionText);
}
