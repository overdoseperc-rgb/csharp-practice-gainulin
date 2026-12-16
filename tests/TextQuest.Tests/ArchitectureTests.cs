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
}
