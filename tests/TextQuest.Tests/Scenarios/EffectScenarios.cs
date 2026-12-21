using TextQuest.Core;
using static TextQuest.Tests.QuestFixture;

namespace TextQuest.Tests.Scenarios;

public class EffectScenarios
{
    [Fact, Trait("Story", "US-05"), Trait("TestStory", "TS-09")]
    public void TS09_ApplyChoiceEffects()
    {
        var session = new GameSession(Load(Demo("radio")));
        Assert.Empty(session.Items);

        session.Choose(1);
        Assert.Equal("key", Assert.Single(session.Items));
        Assert.False(session.GetChoices()[0].Available);
        Assert.True(session.GetChoices()[1].Available);

        session.Choose(2);
        Assert.Empty(session.Items);
        Assert.Equal("studio", session.SceneId);
        Assert.Equal(99, session.Hp);
        Assert.False(session.GetChoices()[1].Available);
        var error = Assert.Throws<ChoiceException>(() => session.Choose(2));
        Assert.Contains("генератор", error.Message);
        Assert.Empty(session.Flags);

        session.Choose(1);
        Assert.Contains("powerOn", session.Flags);
        var send = session.GetChoices()[1];
        Assert.Equal("send", send.Id);
        Assert.True(send.Available);
    }

    [Fact, Trait("Story", "US-05"), Trait("TestStory", "TS-10")]
    public void TS10_CapHealing()
    {
        var session = new GameSession(Load(Demo("radio")));
        session.Choose(1);
        session.Choose(2);
        Assert.Equal(99, session.Hp);

        session.Choose(3);

        Assert.Equal(100, session.Hp);
        Assert.Equal("treated", Assert.Single(session.Flags));
        Assert.False(session.GetChoices()[2].Available);
        var error = Assert.Throws<ChoiceException>(() => session.Choose(3));
        Assert.Equal("Аптечка уже использована.", error.Message);
        Assert.Equal(100, session.Hp);
        Assert.Equal("studio", session.SceneId);
    }
}
