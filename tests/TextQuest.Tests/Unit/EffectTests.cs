using TextQuest.Core;
using static TextQuest.Tests.QuestFixture;

namespace TextQuest.Tests.Unit;

public class EffectTests
{
    private static GameSession WithEffect(string effect)
    {
        string json = Minimal.Replace("\"to\":\"street\"", $"\"to\":\"street\",\"effect\":{effect}");
        return new GameSession(Load(json));
    }

    [Theory]
    [InlineData(int.MinValue, 0)]
    [InlineData(-70, 0)]
    [InlineData(-69, 1)]
    [InlineData(0, 70)]
    [InlineData(29, 99)]
    [InlineData(int.MaxValue, 100)]
    public void HealthStaysWithinBounds(int delta, int expected)
    {
        var session = WithEffect($$"""{"hp":{{delta}}}""");

        session.Choose(1);

        Assert.Equal(expected, session.Hp);
    }

    [Fact]
    public void LethalEffectTakesPriorityOverEnding()
    {
        var session = WithEffect("""{"hp":-70}""");

        session.Choose(1);

        Assert.True(session.CurrentScene.Ending);
        Assert.Equal(GameStatus.Dead, session.Status);
        Assert.Empty(session.GetChoices());
        Assert.Throws<ChoiceException>(() => session.Choose(1));
    }

    [Fact]
    public void MissingCostCancelsAllEffects()
    {
        var session = WithEffect("""{"take":"coin","give":"food","set":"fed","hp":10}""");

        Assert.Throws<ChoiceException>(() => session.Choose(1));

        Assert.Equal("map", Assert.Single(session.Items));
        Assert.Empty(session.Flags);
        Assert.Equal(70, session.Hp);
        Assert.Equal("hall", session.SceneId);
    }

    [Fact]
    public void CanExchangeAnItemAndSetAFlag()
    {
        var session = WithEffect("""{"take":"map","give":"ticket","set":"paid"}""");

        session.Choose(1);

        Assert.Equal("ticket", Assert.Single(session.Items));
        Assert.Equal("paid", Assert.Single(session.Flags));
    }

    [Fact]
    public void RestartDoesNotInheritInventoryOrFlags()
    {
        var quest = Load(Demo("radio"));
        var first = new GameSession(quest);
        first.Choose(1);
        first.Choose(2);
        first.Choose(1);

        var second = new GameSession(quest);
        second.Choose(1);

        Assert.Empty(second.Flags);
        Assert.Equal(100, second.Hp);
        Assert.Equal("key", Assert.Single(second.Items));
        Assert.Empty(first.Items);
        Assert.Contains("powerOn", first.Flags);
        Assert.Equal(99, first.Hp);
    }

    [Theory]
    [InlineData("take")]
    [InlineData("give")]
    [InlineData("set")]
    public void InvalidEffectNameIsRejectedOnLoad(string field)
    {
        var error = Assert.Throws<QuestFormatException>(() => WithEffect($$"""{"{{field}}":" "}"""));

        Assert.Contains($"hall.go.effect.{field}", error.Message);
    }
}
