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
                var quest = loader.Load(path);
                Console.WriteLine($"{quest.Title} · {quest.Hp} HP");
                Console.WriteLine(quest.Scenes[quest.Start].Text);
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
}
