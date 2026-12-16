using TextQuest.Core;

namespace TextQuest.Tests;

public class ArchitectureTests
{
    [Fact]
    public void Core_DoesNotReferenceAppConsoleOrHttpClient()
    {
        var dependencies = typeof(ITextStorage).Assembly.GetReferencedAssemblies();

        Assert.DoesNotContain(dependencies, assembly =>
            assembly.Name is "TextQuest.App" or "System.Console" or "System.Net.Http");
    }

    [Fact]
    public void Turn_RecordsBothScenesAndHealthAfterChoice()
    {
        var turn = new Turn("hall", "open", "studio", 99);

        Assert.Equal("hall", turn.From);
        Assert.Equal("open", turn.ChoiceId);
        Assert.Equal("studio", turn.To);
        Assert.Equal(99, turn.HpAfter);
    }
}
