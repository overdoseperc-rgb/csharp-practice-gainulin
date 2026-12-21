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
            ShowScene(session);
            if (session.Status == GameStatus.Playing)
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

    private static void ShowScene(GameSession session)
    {
        Console.WriteLine();
        Console.WriteLine($"{session.Quest.Title} · {session.Hp} HP");
        Console.WriteLine(session.CurrentScene.Text);
        if (session.Status == GameStatus.Completed)
        {
            Console.WriteLine("Конец истории.");
            return;
        }

        foreach (var choice in session.GetChoices())
        {
            string note = choice.Available ? "" : " [закрыто]";
            Console.WriteLine($"{choice.Number}. {choice.Text}{note}");
        }
    }
}
