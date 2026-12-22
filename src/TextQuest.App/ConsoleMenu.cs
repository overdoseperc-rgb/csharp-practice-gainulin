using TextQuest.Core;

namespace TextQuest.App;

internal static class ConsoleMenu
{
    public static void Run()
    {
        var storage = new FileStorage();
        var loader = new QuestLoader(storage);
        var saves = new SaveService(storage);
        Console.WriteLine("Движок текстовых квестов");
        while (true)
        {
            Console.Write("Файл квеста (Enter для выхода)> ");
            string? path = Console.ReadLine()?.Trim().Trim('"');
            if (string.IsNullOrWhiteSpace(path))
                return;

            try
            {
                Play(loader.Load(path), saves);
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

    private static void Play(Quest quest, SaveService saves)
    {
        var session = new GameSession(quest);
        while (true)
        {
            bool hasMoves = ShowScene(session);
            if (hasMoves)
                Console.Write("Номер действия, ");
            Console.Write("H — журнал, S — сохранить, L — загрузить, R — заново, Enter — к файлам > ");
            string? input = Console.ReadLine()?.Trim();
            if (string.IsNullOrEmpty(input))
                return;

            string command = input.ToUpperInvariant();
            switch (command)
            {
                case "H":
                    ShowHistory(session);
                    continue;
                case "R":
                    session = new GameSession(quest);
                    continue;
                case "S":
                case "L":
                    session = UseSlot(saves, session, saving: command == "S");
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

    private static GameSession UseSlot(SaveService saves, GameSession session, bool saving)
    {
        Console.Write("Имя слота (Enter — отмена) > ");
        string? name = Console.ReadLine()?.Trim();
        if (string.IsNullOrEmpty(name))
            return session;
        if (name.Length > 40 || name.Any(c => !char.IsLetterOrDigit(c) && c != '-' && c != '_'))
        {
            Console.WriteLine("В имени слота допустимы буквы, цифры, дефис и подчёркивание. Максимум 40 символов.");
            return session;
        }

        string path = Path.Combine("saves", $"slot-{name}.json");
        try
        {
            if (!saving)
            {
                var restored = saves.Load(session.Quest, path);
                Console.WriteLine($"Партия загружена из слота «{name}».");
                return restored;
            }

            if (File.Exists(path))
            {
                Console.Write($"Заменить сохранение «{name}»? Введите «да» или Y > ");
                if (Console.ReadLine()?.Trim().ToUpperInvariant() is not ("ДА" or "Y"))
                {
                    Console.WriteLine("Сохранение отменено.");
                    return session;
                }
            }

            saves.Save(session, path);
            Console.WriteLine($"Партия сохранена в {path}.");
        }
        catch (SaveException ex)
        {
            Console.WriteLine(ex.Message);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            Console.WriteLine(saving ? "Не удалось записать сохранение." : "Слот не найден или недоступен.");
        }
        return session;
    }

    private static void ShowHistory(GameSession session)
    {
        Console.WriteLine();
        Console.WriteLine("Журнал прохождения");
        if (session.History.Count == 0)
            Console.WriteLine("Пока нет ходов.");

        int number = 1;
        foreach (var turn in session.History)
        {
            var scene = session.Quest.Scenes[turn.From];
            string text = scene.Choices.First(choice => choice.Id == turn.ChoiceId).Text;
            Console.WriteLine($"{number++}. {text} ({turn.From} → {turn.To}) · {turn.HpAfter} HP");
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
            Console.WriteLine($"Конец истории. Финал «{session.SceneId}».");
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
        Console.WriteLine("Все действия закрыты. Загрузите сохранение или начните заново.");
        return false;
    }
}
