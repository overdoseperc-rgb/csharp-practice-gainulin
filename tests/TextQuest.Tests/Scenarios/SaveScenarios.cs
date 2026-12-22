using TextQuest.Core;
using static TextQuest.Tests.QuestFixture;

namespace TextQuest.Tests.Scenarios;

public class SaveScenarios
{
    [Fact, Trait("Story", "US-07"), Trait("TestStory", "TS-13")]
    public void TS13_ResumeAndFinish()
    {
        var saves = new SaveService(new MemoryStorage());
        var quest = Load(Demo("radio"));
        var original = new GameSession(quest);
        original.Choose(1);
        original.Choose(2);
        original.Choose(1);
        saves.Save(original, "demo");
        original.Choose(4);
        Assert.Equal("street", original.SceneId);

        var restored = saves.Load(quest, "demo");

        Assert.Equal(GameStatus.Playing, restored.Status);
        Assert.Equal("studio", restored.SceneId);
        Assert.Equal(99, restored.Hp);
        Assert.Empty(restored.Items);
        Assert.Equal("powerOn", Assert.Single(restored.Flags));
        Assert.Equal(new[] { "take", "open", "power" }, restored.History.Select(turn => turn.ChoiceId));
        Assert.True(restored.GetChoices()[1].Available);

        restored.Choose(2);

        Assert.Equal("signal", restored.SceneId);
        Assert.Equal(GameStatus.Completed, restored.Status);
        Assert.Equal(new[] { "take", "open", "power", "send" }, restored.History.Select(turn => turn.ChoiceId));
        Assert.Equal("quit", original.History[^1].ChoiceId);
    }

    [Fact, Trait("Story", "US-07"), Trait("TestStory", "TS-14")]
    public void TS14_RejectWrongVersion()
    {
        var saves = new SaveService(new MemoryStorage());
        string json = Demo("radio");
        var old = new GameSession(Load(json));
        old.Choose(1);
        saves.Save(old, "demo");
        var current = new GameSession(Load(json.Replace("\"version\": 1", "\"version\": 2")));

        var error = Assert.Throws<SaveException>(() => { current = saves.Load(current.Quest, "demo"); });

        Assert.Contains("версия", error.Message);
        Assert.Equal(2, current.Quest.Version);
        Assert.Equal("hall", current.SceneId);
        Assert.Equal(100, current.Hp);
        Assert.Empty(current.Items);
        Assert.Empty(current.History);
    }
}
