using System.Collections.Immutable;

namespace TextQuest.Core;

public sealed class Quest
{
    internal Quest(QuestData data, Dictionary<string, Scene> scenes)
    {
        Id = data.Id;
        Version = data.Version;
        Title = data.Title;
        Start = data.Start;
        Hp = data.Hp;
        Items = data.Items;
        Flags = data.Flags;
        Scenes = scenes.AsReadOnly();
    }

    public string Id { get; }
    public int Version { get; }
    public string Title { get; }
    public string Start { get; }
    public int Hp { get; }
    public ImmutableArray<string> Items { get; }
    public ImmutableArray<string> Flags { get; }
    public IReadOnlyDictionary<string, Scene> Scenes { get; }
}

internal sealed record QuestData(string Id, int Version, string Title, string Start, int Hp,
    ImmutableArray<string> Items, ImmutableArray<string> Flags, ImmutableArray<Scene> Scenes);

public sealed record Scene(string Id, string Text, ImmutableArray<Choice> Choices, bool Ending = false);
public sealed record Choice(string Id, string Text, string To, Condition? When = null, Effect? Effect = null);

public sealed record Condition(string? Item = null, string? Flag = null, int? MinHp = null,
    Condition? Not = null, ImmutableArray<Condition>? All = null, ImmutableArray<Condition>? Any = null);

public sealed record Effect(string? Take = null, string? Give = null, string? Set = null, int Hp = 0);
