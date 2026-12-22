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
    private readonly List<Turn> history = [];

    public GameSession(Quest quest)
    {
        Quest = quest;
        SceneId = quest.Start;
        Hp = quest.Hp;
        items = new HashSet<string>(quest.Items, StringComparer.Ordinal);
        flags = new HashSet<string>(quest.Flags, StringComparer.Ordinal);
        Items = items.AsReadOnly();
        Flags = flags.AsReadOnly();
        History = history.AsReadOnly();
    }

    public Quest Quest { get; }
    public string SceneId { get; private set; }
    public Scene CurrentScene => Quest.Scenes[SceneId];
    public int Hp { get; private set; }
    public IReadOnlySet<string> Items { get; }
    public IReadOnlySet<string> Flags { get; }
    public IReadOnlyList<Turn> History { get; }

    public GameStatus Status => Hp switch
    {
        0 => GameStatus.Dead,
        _ when CurrentScene.Ending => GameStatus.Completed,
        _ => GameStatus.Playing
    };

    public IReadOnlyList<MenuChoice> GetChoices()
    {
        if (Status != GameStatus.Playing)
            return [];

        return CurrentScene.Choices.Select((choice, index) =>
            new MenuChoice(index + 1, choice.Id, choice.Text, BlockReason(choice))).ToArray();
    }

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

        string from = SceneId;
        if (choice.Effect is { } effect)
            Apply(effect);
        SceneId = choice.To;
        history.Add(new Turn(from, choice.Id, SceneId, Hp));
    }

    private string? BlockReason(Choice choice)
    {
        if (choice.When?.BlockReason(this) is string reason)
            return choice.LockedText ?? reason;
        if (choice.Effect?.Take is string item && !items.Contains(item))
            return choice.LockedText ?? $"Нужен предмет «{item}».";
        return null;
    }

    private void Apply(Effect effect)
    {
        if (effect.Take is string spent)
            items.Remove(spent);
        if (effect.Give is string received)
            items.Add(received);
        if (effect.Set is string flag)
            flags.Add(flag);

        // Приводим к long до сложения, чтобы большой бонус не превратился в урон.
        Hp = (int)Math.Clamp((long)Hp + effect.Hp, 0, 100);
    }
}

public sealed record Turn(string From, string ChoiceId, string To, int HpAfter);
public enum GameStatus { Playing, Completed, Dead }
