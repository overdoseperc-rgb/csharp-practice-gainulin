using TextQuest.Core;
using static TextQuest.Tests.QuestFixture;

namespace TextQuest.Tests.Unit;

public class HistoryTests
{
    [Fact]
    public void InvalidNumberAndLockedDoorDoNotRecordTurns()
    {
        var session = new GameSession(Load(Demo("radio")));

        Assert.Throws<ChoiceException>(() => session.Choose(0));
        Assert.Throws<ChoiceException>(() => session.Choose(2));
        session.Choose(1);
        Assert.Throws<ChoiceException>(() => session.Choose(1));

        Assert.Equal("take", Assert.Single(session.History).ChoiceId);
    }

    [Fact]
    public void SelfLoopKeepsEachVisitInOrder()
    {
        var session = new GameSession(Load(GraphJson(("A", ["A", "B"]), ("B", null))));

        session.Choose(1);
        session.Choose(1);
        session.Choose(2);

        Assert.Equal(new[] { "go1", "go1", "go2" }, session.History.Select(turn => turn.ChoiceId));
        Assert.Equal("B", session.History[2].To);
    }

    [Fact]
    public void HealingDoesNotChangeTheHealthRecordedAtTheDoor()
    {
        var session = new GameSession(Load(Demo("radio")));
        session.Choose(1);
        session.Choose(2);

        session.Choose(3);

        Assert.Equal(99, session.History[1].HpAfter);
        Assert.Equal(100, session.History[2].HpAfter);
    }

    [Fact]
    public void RestartHasItsOwnHistoryAndCannotChangeTheFirstEnding()
    {
        var quest = Load(Demo("radio"));
        var first = new GameSession(quest);
        first.Choose(4);

        var second = new GameSession(quest);
        Assert.Empty(second.History);
        second.Choose(1);

        Assert.Throws<ChoiceException>(() => first.Choose(1));
        Assert.Equal(new Turn("hall", "leave", "street", 100), Assert.Single(first.History));
        Assert.Equal("take", Assert.Single(second.History).ChoiceId);
    }
}
