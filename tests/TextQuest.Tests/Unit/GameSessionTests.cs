using TextQuest.Core;
using static TextQuest.Tests.QuestFixture;

namespace TextQuest.Tests.Unit;

public class GameSessionTests
{
    [Fact]
    public void MenuKeepsNumbersAndOrderFromFile()
    {
        var session = new GameSession(Load(Demo("ferry")));

        var choices = session.GetChoices();

        Assert.Collection(choices,
            first => Assert.Equal((1, "answer", true), (first.Number, first.Id, first.Available)),
            last => Assert.Equal((2, "board", true), (last.Number, last.Id, last.Available)));
    }

    [Theory]
    [InlineData(1, "bridge")]
    [InlineData(2, "shore")]
    public void NumberUsesCurrentScene(int secondChoice, string ending)
    {
        var session = new GameSession(Load(Demo("ferry")));
        session.Choose(1);

        session.Choose(secondChoice);

        Assert.Equal(ending, session.SceneId);
        Assert.Equal(GameStatus.Completed, session.Status);
        Assert.Empty(session.GetChoices());
    }

    [Theory]
    [InlineData(int.MinValue)]
    [InlineData(-1)]
    [InlineData(int.MaxValue)]
    public void InvalidNumberLeavesMenuAndItemsIntact(int number)
    {
        var session = new GameSession(Load(Minimal));
        var before = session.GetChoices();

        Assert.Throws<ChoiceException>(() => session.Choose(number));

        Assert.Equal(before, session.GetChoices());
        Assert.Equal("map", Assert.Single(session.Items));
        Assert.Equal("hall", session.SceneId);
    }

    [Fact]
    public void StartingAtEndingAllowsNoMoves()
    {
        var session = new GameSession(Load(GraphJson(("end", null))));

        Assert.Equal(GameStatus.Completed, session.Status);
        Assert.Throws<ChoiceException>(() => session.Choose(1));
        Assert.Equal("end", session.SceneId);
    }

    [Fact]
    public void SelfLoopKeepsOtherExitsAvailable()
    {
        var session = new GameSession(Load(GraphJson(("A", ["A", "B"]), ("B", null))));

        session.Choose(1);

        Assert.Equal(GameStatus.Playing, session.Status);
        Assert.Equal("A", session.SceneId);
        session.Choose(2);
        Assert.Equal("B", session.SceneId);
    }
}
