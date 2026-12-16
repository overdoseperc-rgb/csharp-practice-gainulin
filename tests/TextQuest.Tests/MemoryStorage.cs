using TextQuest.Core;

namespace TextQuest.Tests;

internal sealed class MemoryStorage : ITextStorage
{
    private readonly Dictionary<string, string> files = new();

    public string Read(string path) => files.TryGetValue(path, out var text)
        ? text
        : throw new FileNotFoundException("Нет файла в памяти.", path);

    public void Write(string path, string content) => files[path] = content;
}
