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
