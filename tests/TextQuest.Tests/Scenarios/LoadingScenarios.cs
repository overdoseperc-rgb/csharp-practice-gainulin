using TextQuest.Core;
using static TextQuest.Tests.QuestFixture;

namespace TextQuest.Tests.Scenarios;

public class LoadingScenarios
{
    [Fact, Trait("Story", "US-01"), Trait("TestStory", "TS-01")]
    public void TS01_LoadDifferentQuests()
    {
        var storage = new MemoryStorage();
        storage.Write("first", Demo("radio"));
        storage.Write("second", Demo("post"));
        var loader = new QuestLoader(storage);

        var radio = loader.Load("first");
        var post = loader.Load("second");

        Assert.Equal(("Последний эфир", "hall"), (radio.Title, radio.Start));
        Assert.Equal(("Письмо на рассвете", "platform"), (post.Title, post.Start));
        Assert.Equal("letter", Assert.Single(post.Items));
        Assert.Empty(radio.Items);
    }

    [Fact, Trait("Story", "US-01"), Trait("TestStory", "TS-02")]
    public void TS02_RejectMissingStart()
    {
        string json = Minimal.Replace("\"start\":\"hall\"", "\"start\":\"attic\"");

        var error = Assert.Throws<QuestFormatException>(() => Load(json));

        Assert.Contains("start", error.Message);
        Assert.Contains("attic", error.Message);
    }
}
