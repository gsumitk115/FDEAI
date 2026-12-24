
using ShopEasy.Agent.Models;

namespace ShopEasy.Agent.Services;

public sealed class DocumentLoader
{
    public async Task<List<LoadedDocument>> LoadDocumentsAsync(
        string folderPath,
        CancellationToken cancellationToken = default)
    {
        if (!Directory.Exists(folderPath))
        {
            throw new DirectoryNotFoundException($"Knowledge base directory not found: {folderPath}");
        }

        var files = Directory.GetFiles(folderPath,"*.md",SearchOption.AllDirectories);
        var documents = new List<LoadedDocument>();

        foreach (var file in files)
        {
            cancellationToken.ThrowIfCancellationRequested();
            var content = await File.ReadAllTextAsync(file,cancellationToken);
            var fileName = Path.GetFileName(file);
            var documentId = Path.GetFileNameWithoutExtension(file).ToLowerInvariant();

            documents.Add(new LoadedDocument
            {
                Id = documentId,
                FileName = fileName,
                FilePath = file,
                Content = content
            });
        }

        return documents;
    }
}

