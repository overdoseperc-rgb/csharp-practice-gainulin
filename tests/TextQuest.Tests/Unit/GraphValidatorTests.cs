using TextQuest.Core;
using static TextQuest.Tests.QuestFixture;

namespace TextQuest.Tests.Unit;

public class GraphValidatorTests
{
    [Fact]
    public void ClosedCycleHasNoRouteToAnEnding()
    {
        string json = GraphJson(("A", ["B", "end"]), ("B", ["C"]), ("C", ["B"]), ("end", null));

        var error = Assert.Throws<QuestFormatException>(() => Load(json));

        Assert.Contains("Из сцены B нет пути к финалу.", error.Message);
        Assert.Contains("Из сцены C нет пути к финалу.", error.Message);
        Assert.DoesNotContain("Из сцены A", error.Message);
    }

    [Fact]
    public void SelfLoopWithoutEndIsRejected()
    {
        string json = GraphJson(("loop", ["loop"]));

        var error = Assert.Throws<QuestFormatException>(() => Load(json));

        Assert.Equal("Из сцены loop нет пути к финалу.", error.Message);
    }

    [Fact]
    public void OnlySceneCanBeAnEnding()
    {
        var quest = Load(GraphJson(("A", null)));

        Assert.True(quest.Scenes[quest.Start].Ending);
    }

    [Fact]
    public void UnreachableEndingIsReportedEvenWhenAnotherEndingIsReachable()
    {
        string json = GraphJson(("A", ["B"]), ("B", null), ("C", null));

        var error = Assert.Throws<QuestFormatException>(() => Load(json));

        Assert.Equal("Сцена C недостижима со старта.", error.Message);
    }

    [Fact]
    public void ParallelChoicesAndMultipleEndingsAreAllowed()
    {
        string json = GraphJson(("A", ["B", "B", "C"]), ("B", ["D"]), ("C", null), ("D", null));

        var quest = Load(json);

        Assert.Equal(3, quest.Scenes["A"].Choices.Length);
        Assert.Equal(2, quest.Scenes.Values.Count(scene => scene.Ending));
    }
}
