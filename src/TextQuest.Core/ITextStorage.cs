namespace TextQuest.Core;

public interface ITextStorage
{
    string Read(string path);
    void Write(string path, string content);
}
