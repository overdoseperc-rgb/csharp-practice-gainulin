using TextQuest.Core;
using static TextQuest.Tests.QuestFixture;

namespace TextQuest.Tests.Unit;

public class ConditionTests
{
    private static GameSession WithCondition(string condition)
    {
        string json = Minimal.Replace("\"to\":\"street\"", $"\"to\":\"street\",\"when\":{condition}");
        return new GameSession(Load(json));
    }

    [Theory]
    [InlineData(0, true)]
    [InlineData(70, true)]
    [InlineData(71, false)]
    [InlineData(100, false)]
    public void HealthThresholdIsInclusive(int threshold, bool allowed)
    {
        var session = WithCondition($$"""{"minHp":{{threshold}}}""");

        Assert.Equal(allowed, Assert.Single(session.GetChoices()).Available);
    }

    [Fact]
    public void NestedNotReversesWholeGroup()
    {
        var session = WithCondition("""
            {"not":{"any":[{"flag":"closed"},{"all":[{"item":"map"},{"minHp":71}]}]}}
            """);

        session.Choose(1);

        Assert.Equal("street", session.SceneId);
    }

    [Theory]
    [InlineData("{}")]
    [InlineData("{\"item\":\" \"}")]
    [InlineData("{\"flag\":\"\"}")]
    [InlineData("{\"minHp\":101}")]
    [InlineData("{\"minHp\":-1}")]
    [InlineData("{\"item\":\"map\",\"flag\":\"ok\"}")]
    [InlineData("{\"all\":[]}")]
    [InlineData("{\"not\":{\"any\":[null]}}")]
    [InlineData("{\"any\":[{\"item\":\"map\"},{}]}")]
    public void InvalidConditionIsRejectedBeforePlay(string condition)
    {
        var error = Assert.Throws<QuestFormatException>(() => WithCondition(condition));

        Assert.Contains("hall.go.when", error.Message);
    }

    [Fact]
    public void ItemDoesNotOverrideHealthRequirement()
    {
        var session = WithCondition("""{"all":[{"item":"map"},{"minHp":71}]}""");

        var error = Assert.Throws<ChoiceException>(() => session.Choose(1));

        Assert.Contains("71 HP", error.Message);
        Assert.Equal(70, session.Hp);
        Assert.False(Assert.Single(session.GetChoices()).Available);
    }

    [Fact]
    public void FlagCanUnlockChoiceWithoutItem()
    {
        string json = Minimal.Replace("\"flags\":[]", "\"flags\":[\"ready\"]")
            .Replace("\"to\":\"street\"", "\"to\":\"street\",\"when\":{\"flag\":\"ready\"}");
        var session = new GameSession(Load(json));

        Assert.True(Assert.Single(session.GetChoices()).Available);
        Assert.Contains("ready", session.Flags);
    }

    [Fact]
    public void CannotSpendMissingItemEvenWithNoCondition()
    {
        string json = Minimal.Replace("\"to\":\"street\"", "\"to\":\"street\",\"effect\":{\"take\":\"coin\"}");
        var session = new GameSession(Load(json));

        var error = Assert.Throws<ChoiceException>(() => session.Choose(1));

        Assert.Contains("coin", error.Message);
        Assert.Equal("hall", session.SceneId);
        Assert.Equal("map", Assert.Single(session.Items));
    }
}
