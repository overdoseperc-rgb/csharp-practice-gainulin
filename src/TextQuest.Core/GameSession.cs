namespace TextQuest.Core;

public sealed class ChoiceException(string message) : Exception(message);

public sealed record MenuChoice(int Number, string Id, string Text, string? BlockReason)
{
    public bool Available => BlockReason is null;
}

public sealed class GameSession
{
    private readonly HashSet<string> items;
    private readonly HashSet<string> flags;

    public GameSession(Quest quest)
    {
        Quest = quest;
        SceneId = quest.Start;
        Hp = quest.Hp;
        items = new HashSet<string>(quest.Items, StringComparer.Ordinal);
        flags = new HashSet<string>(quest.Flags, StringComparer.Ordinal);
        Items = items.AsReadOnly();
        Flags = flags.AsReadOnly();
    }

    public Quest Quest { get; }
    public string SceneId { get; private set; }
    public Scene CurrentScene => Quest.Scenes[SceneId];
    public int Hp { get; private set; }
    public IReadOnlySet<string> Items { get; }
    public IReadOnlySet<string> Flags { get; }
    public GameStatus Status => CurrentScene.Ending ? GameStatus.Completed : GameStatus.Playing;

    public IReadOnlyList<MenuChoice> GetChoices() =>
        CurrentScene.Choices.Select((choice, index) =>
            new MenuChoice(index + 1, choice.Id, choice.Text, BlockReason(choice))).ToArray();

    public void Choose(int number)
    {
        if (Status != GameStatus.Playing)
            throw new ChoiceException("Партия уже завершена.");

        var choices = CurrentScene.Choices;
        if (number < 1 || number > choices.Length)
            throw new ChoiceException($"Введите номер от 1 до {choices.Length}.");

        var choice = choices[number - 1];
        if (BlockReason(choice) is string reason)
            throw new ChoiceException(reason);

        SceneId = choice.To;
    }

    private string? BlockReason(Choice choice)
    {
        if (choice.When?.BlockReason(this) is string reason)
            return reason;
        if (choice.Effect?.Take is string item && !items.Contains(item))
            return $"Нужен предмет «{item}».";
        return choice.Effect is null ? null : "Эффект этого действия пока не поддерживается.";
    }
}

public sealed record Turn(string From, string ChoiceId, string To, int HpAfter);
public enum GameStatus { Playing, Completed, Dead }
