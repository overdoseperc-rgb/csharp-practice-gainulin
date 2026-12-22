using System.Text.Json;

namespace TextQuest.Core;

public sealed class SaveException(string message, Exception? inner = null) : Exception(message, inner);

public sealed class SaveService(ITextStorage storage)
{
    private sealed record SaveData(string QuestId, int Version, IReadOnlyList<Turn> History);

    private static readonly JsonSerializerOptions Options = new(QuestLoader.Options)
    {
        WriteIndented = true
    };

    public void Save(GameSession session, string path)
    {
        var data = new SaveData(session.Quest.Id, session.Quest.Version, session.History);
        storage.Write(path, JsonSerializer.Serialize(data, Options));
    }

    public GameSession Load(Quest quest, string path)
    {
        string json = storage.Read(path);
        SaveData data;
        try
        {
            data = JsonSerializer.Deserialize<SaveData>(json, Options)
                ?? throw new SaveException("Нет данных о партии.");
        }
        catch (JsonException ex)
        {
            throw new SaveException($"Неверный формат сохранения в {ex.Path}.", ex);
        }

        if (data.QuestId != quest.Id)
            throw new SaveException("Сохранение относится к другому квесту.");
        if (data.Version != quest.Version)
            throw new SaveException($"Несовместимая версия квеста. В сохранении {data.Version}, открыта {quest.Version}.");

        // Состояние героя определяется правилами квеста и допустимыми ходами.
        var restored = new GameSession(quest);
        foreach (var turn in data.History)
        {
            int number = restored.History.Count + 1;
            if (turn is null || turn.From != restored.SceneId)
                throw new SaveException($"Ход № {number} начинается в неверной сцене.");

            var choice = restored.GetChoices().FirstOrDefault(item => item.Id == turn.ChoiceId);
            if (choice is not { Available: true })
                throw new SaveException($"Действие в ходе № {number} отсутствует или закрыто.");

            restored.Choose(choice.Number);
            if (restored.History[^1] != turn)
                throw new SaveException($"Результат хода № {number} не совпадает с сохранением.");
        }

        return restored;
    }
}
