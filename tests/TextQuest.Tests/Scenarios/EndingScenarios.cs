using TextQuest.Core;
using static TextQuest.Tests.QuestFixture;

namespace TextQuest.Tests.Scenarios;

public class EndingScenarios
{
    [Fact, Trait("Story", "US-06"), Trait("TestStory", "TS-11")]
    public void TS11_FinishWithHistory()
    {
        var session = new GameSession(Load(Demo("radio")));
        Assert.Empty(session.History);

        session.Choose(1);
        session.Choose(2);
        session.Choose(1);
        session.Choose(2);

        Assert.Equal(GameStatus.Completed, session.Status);
        Assert.Equal("signal", session.SceneId);
        Assert.Equal(99, session.Hp);
        Assert.Equal(new[]
        {
            new Turn("hall", "take", "hall", 100),
            new Turn("hall", "open", "studio", 99),
            new Turn("studio", "power", "studio", 99),
            new Turn("studio", "send", "signal", 99)
        }, session.History);
    }

    [Fact, Trait("Story", "US-06"), Trait("TestStory", "TS-12")]
    public void TS12_StopAtZeroHealth()
    {
        string json = Demo("radio").Replace("\"hp\": 100", "\"hp\": 1");
        var session = new GameSession(Load(json));
        Assert.Equal(1, session.Hp);

        session.Choose(3);
        Assert.Throws<ChoiceException>(() => session.Choose(4));

        Assert.Equal(GameStatus.Dead, session.Status);
        Assert.Equal(0, session.Hp);
        Assert.Equal("hall", session.SceneId);
        Assert.Equal(new Turn("hall", "wire", "hall", 0), Assert.Single(session.History));
    }
}
