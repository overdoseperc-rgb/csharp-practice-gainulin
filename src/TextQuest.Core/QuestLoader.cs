using System.Text.Json;
using System.Text.Json.Serialization;

namespace TextQuest.Core;

public sealed class QuestFormatException(string message, Exception? inner = null) : Exception(message, inner);

public sealed class QuestLoader(ITextStorage storage)
{
    internal static readonly JsonSerializerOptions Options = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        AllowDuplicateProperties = false,
        UnmappedMemberHandling = JsonUnmappedMemberHandling.Disallow,
        RespectRequiredConstructorParameters = true,
        RespectNullableAnnotations = true
    };

    public Quest Load(string path)
    {
        string json = storage.Read(path);
        try
        {
            var data = JsonSerializer.Deserialize<QuestData>(json, Options)
                ?? throw new QuestFormatException("Вместо квеста получен null.");
            return CreateQuest(data);
        }
        catch (JsonException ex)
        {
            throw new QuestFormatException($"Ошибка JSON в {ex.Path} (строка {ex.LineNumber + 1}). {ex.Message}", ex);
        }
    }

    private static Quest CreateQuest(QuestData data)
    {
        RequireText(data.Id, "id");
        RequireText(data.Title, "title");
        RequireText(data.Start, "start");
        if (data.Version < 1)
            throw new QuestFormatException("version должна быть положительной.");
        if (data.Hp is < 1 or > 100)
            throw new QuestFormatException("Начальное здоровье hp должно быть от 1 до 100.");
        CheckNames(data.Items, "items");
        CheckNames(data.Flags, "flags");

        var scenes = new Dictionary<string, Scene>(StringComparer.Ordinal);
        foreach (var scene in data.Scenes)
        {
            if (scene is null)
                throw new QuestFormatException("В scenes есть пустая сцена.");
            RequireText(scene.Id, "scene.id");
            RequireText(scene.Text, $"{scene.Id}.text");
            if (!scenes.TryAdd(scene.Id, scene))
                throw new QuestFormatException($"Повторяется сцена {scene.Id}.");
            if (scene.Ending && scene.Choices.Length > 0)
                throw new QuestFormatException($"В финале {scene.Id} не должно быть действий.");
            CheckChoices(scene);
        }

        if (!scenes.ContainsKey(data.Start))
            throw new QuestFormatException($"Поле start указывает на неизвестную сцену {data.Start}.");

        var quest = new Quest(data, scenes);
        var errors = GraphValidator.Validate(quest);
        if (errors.Count > 0)
            throw new QuestFormatException(string.Join(Environment.NewLine, errors));
        return quest;
    }

    private static void CheckChoices(Scene scene)
    {
        var ids = new HashSet<string>(StringComparer.Ordinal);
        foreach (var choice in scene.Choices)
        {
            if (choice is null)
                throw new QuestFormatException($"Пустое действие в сцене {scene.Id}.");
            RequireText(choice.Id, $"{scene.Id}.choice.id");
            RequireText(choice.Text, $"{scene.Id}.{choice.Id}.text");
            RequireText(choice.To, $"{scene.Id}.{choice.Id}.to");
            if (choice.LockedText is not null)
                RequireText(choice.LockedText, $"{scene.Id}.{choice.Id}.lockedText");
            choice.When?.Validate($"{scene.Id}.{choice.Id}.when");
            if (choice.Effect is { } effect)
                CheckEffect(effect, $"{scene.Id}.{choice.Id}.effect");
            if (!ids.Add(choice.Id))
                throw new QuestFormatException($"Повтор действия {choice.Id} в сцене {scene.Id}.");
        }
    }

    private static void CheckEffect(Effect effect, string path)
    {
        if (effect.Take is not null)
            RequireText(effect.Take, $"{path}.take");
        if (effect.Give is not null)
            RequireText(effect.Give, $"{path}.give");
        if (effect.Set is not null)
            RequireText(effect.Set, $"{path}.set");
    }

    private static void CheckNames(IEnumerable<string> names, string field)
    {
        var seen = new HashSet<string>(StringComparer.Ordinal);
        foreach (var name in names)
        {
            RequireText(name, field);
            if (!seen.Add(name))
                throw new QuestFormatException($"В {field} повторяется {name}.");
        }
    }

    private static void RequireText(string value, string field)
    {
        if (string.IsNullOrWhiteSpace(value))
            throw new QuestFormatException($"Поле {field} не может быть пустым.");
    }
}
