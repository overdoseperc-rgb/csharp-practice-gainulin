using TextQuest.Core;

namespace TextQuest.App;

internal sealed class FileStorage : ITextStorage
{
    public string Read(string path) => throw new NotImplementedException();

    public void Write(string path, string content) => throw new NotImplementedException();
}
