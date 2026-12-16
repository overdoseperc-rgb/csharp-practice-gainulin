using System.Text.Json;
using TextQuest.Core;

namespace TextQuest.Tests;

internal static class QuestFixture
{
    public const string Minimal = """
        {
          "id":"walk", "version":1, "title":"Прогулка", "start":"hall",
          "hp":70, "items":["map"], "flags":[],
          "scenes":[
            {"id":"hall","text":"Холл","choices":[{"id":"go","text":"Выйти","to":"street"}]},
            {"id":"street","text":"Улица","ending":true,"choices":[]}
          ]
        }
        """;

    // null обозначает финал, пустой массив — обычную сцену без выходов.
    public static string GraphJson(params (string Id, string[]? Targets)[] nodes) =>
        JsonSerializer.Serialize(new
        {
            id = "graph",
            version = 1,
            title = "Тестовый маршрут",
            start = nodes[0].Id,
            hp = 70,
            items = new[] { "map" },
            flags = Array.Empty<string>(),
            scenes = nodes.Select(node => new
            {
                id = node.Id,
                text = $"Сцена {node.Id}",
                ending = node.Targets is null,
                choices = (node.Targets ?? []).Select((to, i) => new
                {
                    id = $"go{i + 1}",
                    text = $"Войти в {to}",
                    to
                })
            })
        });

    public static Quest Load(string json)
    {
        var storage = new MemoryStorage();
        storage.Write("quest", json);
        return new QuestLoader(storage).Load("quest");
    }

    public static string Demo(string id)
    {
        using var stream = typeof(QuestFixture).Assembly.GetManifestResourceStream($"{id}.json")
            ?? throw new InvalidOperationException($"Нет тестового ресурса {id}.json");
        using var reader = new StreamReader(stream);
        return reader.ReadToEnd();
    }
}
