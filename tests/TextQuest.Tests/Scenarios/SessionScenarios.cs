using TextQuest.Core;
using static TextQuest.Tests.QuestFixture;

namespace TextQuest.Tests.Scenarios;

public class SessionScenarios
{
    [Fact, Trait("Story", "US-03"), Trait("TestStory", "TS-05")]
    public void TS05_RestartIndependently()
    {
        var quest = Load(GraphJson(("A", ["B"]), ("B", ["C"]), ("C", null)));
        var first = new GameSession(quest);
        first.Choose(1);

        var second = new GameSession(quest);

        Assert.Equal("B", first.SceneId);
        Assert.Equal("A", second.SceneId);
        Assert.Equal(70, second.Hp);
        Assert.Equal("map", Assert.Single(second.Items));
        Assert.Empty(second.Flags);
        Assert.Equal("Войти в B", Assert.Single(second.GetChoices()).Text);
    }

    [Fact, Trait("Story", "US-03"), Trait("TestStory", "TS-06")]
    public void TS06_RejectOutsideMenu()
    {
        var quest = Load(GraphJson(("A", ["B", "C"]), ("B", null), ("C", null)));
        var session = new GameSession(quest);

        foreach (int number in new[] { 0, 3 })
        {
            Assert.Throws<ChoiceException>(() => session.Choose(number));
            Assert.Equal("A", session.SceneId);
            Assert.Equal(70, session.Hp);
        }

        session.Choose(2);

        Assert.Equal("C", session.SceneId);
    }
}
