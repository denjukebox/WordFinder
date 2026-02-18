using WordFinder.Interfaces;

namespace WordFinder.Business.Streams;

public class FileStreamProvider(string filePath, FileMode? fileMode) : IStreamProvider
{
    public Stream GetStream()
    {
        if (!File.Exists(filePath))
        {
            throw new FileNotFoundException("File not found", filePath);
        }

        return File.Open(filePath, fileMode ?? FileMode.Open);
    }
}
