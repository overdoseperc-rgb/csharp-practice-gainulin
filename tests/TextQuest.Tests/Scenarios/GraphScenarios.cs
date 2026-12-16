using TextQuest.Core;
using static TextQuest.Tests.QuestFixture;

namespace TextQuest.Tests.Scenarios;

public class GraphScenarios
{
    [Fact, Trait("Story", "US-02"), Trait("TestStory", "TS-03")]
    public void TS03_AcceptLoopWithExit()
    {
        string json = GraphJson(("A", ["B", "C"]), ("B", ["A"]), ("C", null));

        var quest = Load(json);

        Assert.Empty(GraphValidator.Validate(quest));
        Assert.Equal("A", Assert.Single(quest.Scenes["B"].Choices).To);
        Assert.True(quest.Scenes["C"].Ending);
    }

    [Fact, Trait("Story", "US-02"), Trait("TestStory", "TS-04")]
    public void TS04_ReportGraphErrors()
    {
        string json = Demo("broken-graph");

        var error = Assert.Throws<QuestFormatException>(() => Load(json));

        string[] lines = error.Message.Split(Environment.NewLine);
        Assert.Equal(3, lines.Length);
        Assert.Contains("Сцена A, действие go2 ведёт в неизвестную сцену X.", lines);
        Assert.Contains("Из сцены B нет пути к финалу.", lines);
        Assert.Contains("Сцена D недостижима со старта.", lines);
    }
}
