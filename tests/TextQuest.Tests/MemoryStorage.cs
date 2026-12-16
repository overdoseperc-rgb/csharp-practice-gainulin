using TextQuest.Core;

namespace TextQuest.Tests;

internal sealed class MemoryStorage : ITextStorage
{
    public string Read(string path) => throw new NotImplementedException();

    public void Write(string path, string content) => throw new NotImplementedException();
}
