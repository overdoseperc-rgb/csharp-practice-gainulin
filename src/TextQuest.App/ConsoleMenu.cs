using TextQuest.Core;

namespace TextQuest.App;

internal static class ConsoleMenu
{
    public static void Run()
    {
        var loader = new QuestLoader(new FileStorage());
        Console.WriteLine("Движок текстовых квестов");
        while (true)
        {
            Console.Write("Файл квеста (Enter для выхода)> ");
            string? path = Console.ReadLine()?.Trim().Trim('"');
            if (string.IsNullOrWhiteSpace(path))
                return;

            try
            {
                Play(loader.Load(path));
            }
            catch (QuestFormatException ex)
            {
                Console.WriteLine(ex.Message);
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException
                or ArgumentException or NotSupportedException)
            {
                Console.WriteLine($"Не удалось открыть файл «{path}». Проверьте путь и права доступа.");
            }
        }
    }

    private static void Play(Quest quest)
    {
        var session = new GameSession(quest);
        while (true)
        {
            bool hasMoves = ShowScene(session);
            if (hasMoves)
                Console.Write("Номер действия, ");
            Console.Write("R — начать заново, Enter — к выбору файла > ");
            string? input = Console.ReadLine()?.Trim();
            if (string.IsNullOrEmpty(input))
                return;
            if (input.Equals("r", StringComparison.OrdinalIgnoreCase))
            {
                session = new GameSession(quest);
                continue;
            }

            if (!int.TryParse(input, out int number))
            {
                Console.WriteLine("Введите целый номер из меню.");
                continue;
            }

            try
            {
                session.Choose(number);
            }
            catch (ChoiceException ex)
            {
                Console.WriteLine(ex.Message);
            }
        }
    }

    private static string Describe(IReadOnlySet<string> values) =>
        values.Count == 0 ? "нет" : string.Join(", ", values.Order(StringComparer.Ordinal));

    private static bool ShowScene(GameSession session)
    {
        Console.WriteLine();
        Console.WriteLine($"{session.Quest.Title} · {session.Hp} HP");
        Console.WriteLine($"Инвентарь — {Describe(session.Items)}");
        Console.WriteLine($"Флаги — {Describe(session.Flags)}");
        if (session.Status == GameStatus.Dead)
        {
            Console.WriteLine("Герой погиб. Партия завершена.");
            return false;
        }

        Console.WriteLine(session.CurrentScene.Text);
        if (session.Status == GameStatus.Completed)
        {
            Console.WriteLine("Конец истории.");
            return false;
        }

        var choices = session.GetChoices();
        foreach (var choice in choices)
        {
            string note = choice.Available ? "" : $" [закрыто] {choice.BlockReason}";
            Console.WriteLine($"{choice.Number}. {choice.Text}{note}");
        }

        if (choices.Any(choice => choice.Available))
            return true;
        Console.WriteLine("Все действия закрыты. Начните заново или выберите другой файл.");
        return false;
    }
}
