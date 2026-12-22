using System.Text;
using TextQuest.Core;

namespace TextQuest.App;

internal sealed class FileStorage : ITextStorage
{
    public string Read(string path) => File.ReadAllText(path);

    public void Write(string path, string content)
    {
        string target = Path.GetFullPath(path);
        string directory = Path.GetDirectoryName(target) ?? throw new IOException("Ожидается имя файла.");
        Directory.CreateDirectory(directory);

        // Старый слот заменяем только после полной записи нового файла в том же каталоге.
        string temp = Path.Combine(directory, Path.GetRandomFileName());
        var stream = new FileStream(temp, FileMode.CreateNew, FileAccess.Write);
        try
        {
            using (stream)
                stream.Write(Encoding.UTF8.GetBytes(content));
            File.Move(temp, target, overwrite: true);
        }
        catch
        {
            File.Delete(temp);
            throw;
        }
    }
}
