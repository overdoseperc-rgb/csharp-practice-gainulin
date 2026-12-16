using TextQuest.Core;

namespace TextQuest.App;

internal sealed class FileStorage : ITextStorage
{
    public string Read(string path) => File.ReadAllText(path);

    public void Write(string path, string content) => File.WriteAllText(path, content);
}
