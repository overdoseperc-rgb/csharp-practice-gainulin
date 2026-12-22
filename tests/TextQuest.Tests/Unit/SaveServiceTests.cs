using System.Text.Json;
using TextQuest.Core;
using static TextQuest.Tests.QuestFixture;

namespace TextQuest.Tests.Unit;

public class SaveServiceTests
{
    private readonly MemoryStorage storage = new();
    private readonly Quest quest = Load(Demo("radio"));

    [Fact]
    public void EmptyHistoryRestoresInitialState()
    {
        var saves = new SaveService(storage);
        var start = Load(Minimal);
        saves.Save(new GameSession(start), "start");

        var session = saves.Load(start, "start");

        Assert.Equal(start.Start, session.SceneId);
        Assert.Equal(70, session.Hp);
        Assert.Equal("map", Assert.Single(session.Items));
        Assert.Empty(session.History);
    }

    [Fact]
    public void SlotsKeepIndependentStates()
    {
        var saves = new SaveService(storage);
        var session = new GameSession(quest);
        session.Choose(1);
        saves.Save(session, "before");
        session.Choose(2);
        saves.Save(session, "after");

        var earlier = saves.Load(quest, "before");
        var later = saves.Load(quest, "after");

        Assert.Equal("key", Assert.Single(earlier.Items));
        Assert.Equal("hall", earlier.SceneId);
        Assert.Empty(later.Items);
        Assert.Equal("studio", later.SceneId);
        Assert.Equal(99, later.Hp);
    }

    [Fact]
    public void DifferentQuestWithSameVersionIsRejected()
    {
        var saves = new SaveService(storage);
        saves.Save(new GameSession(quest), "demo");

        var error = Assert.Throws<SaveException>(() => saves.Load(Load(Demo("post")), "demo"));

        Assert.Contains("другому квесту", error.Message);
    }

    [Theory]
    [InlineData("{")]
    [InlineData("null")]
    [InlineData("{}")]
    [InlineData("""{"questId":"radio","version":1,"history":null}""")]
    [InlineData("""{"questId":"radio","version":1,"history":[null]}""")]
    [InlineData("""{"questId":"radio","version":1,"history":[],"hp":1000}""")]
    public void BrokenSaveIsRejected(string json)
    {
        storage.Write("bad", json);
        var saves = new SaveService(storage);

        Assert.Throws<SaveException>(() => saves.Load(quest, "bad"));
    }

    [Theory]
    [InlineData("studio", "open", "studio", 99)]
    [InlineData("hall", "missing", "studio", 99)]
    [InlineData("hall", "take", "hall", 100)]
    [InlineData("hall", "open", "street", 99)]
    [InlineData("hall", "open", "studio", 100)]
    public void InvalidSecondTurnDoesNotReplaceCurrentSession(string from, string id, string to, int hp)
    {
        var saves = new SaveService(storage);
        var session = new GameSession(quest);
        session.Choose(4);
        Turn[] history = [new("hall", "take", "hall", 100), new(from, id, to, hp)];
        storage.Write("bad", JsonSerializer.Serialize(new { questId = "radio", version = 1, history },
            JsonSerializerOptions.Web));

        var error = Assert.Throws<SaveException>(() => { session = saves.Load(quest, "bad"); });

        Assert.Contains("№ 2", error.Message);
        Assert.Equal("street", session.SceneId);
        Assert.Equal("leave", Assert.Single(session.History).ChoiceId);
        Assert.Empty(session.Items);
    }

    [Theory]
    [InlineData(3, GameStatus.Dead)]
    [InlineData(4, GameStatus.Completed)]
    public void FinishedGameRemainsFinished(int choice, GameStatus status)
    {
        var saves = new SaveService(storage);
        var session = new GameSession(quest);
        session.Choose(choice);
        saves.Save(session, "end");

        var restored = saves.Load(quest, "end");

        Assert.Equal(status, restored.Status);
        Assert.Equal(session.History, restored.History);
        Assert.Throws<ChoiceException>(() => restored.Choose(1));
    }
}
