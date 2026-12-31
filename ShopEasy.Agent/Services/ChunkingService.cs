
using System.Text;
using System.Text.RegularExpressions;
using ShopEasy.Agent.Models;

namespace ShopEasy.Agent.Services;

public sealed class ChunkingService
{
    private readonly int _maxChunkSize;
    private readonly int _overlapSize;

    public ChunkingService( int maxChunkSize = 2000,int overlapSize = 200)
    {
        if (maxChunkSize <= 0)
            throw new ArgumentOutOfRangeException(nameof(maxChunkSize));

        if (overlapSize < 0 || overlapSize >= maxChunkSize)
            throw new ArgumentOutOfRangeException(nameof(overlapSize));

        _maxChunkSize = maxChunkSize;
        _overlapSize = overlapSize;
    }

    public List<DocumentChunk> CreateChunks(IReadOnlyList<LoadedDocument> documents)
    {
        var allChunks = new List<DocumentChunk>();
        foreach (var document in documents)
        {
            var paragraphs = Regex.Split(document.Content.Trim(), @"\r?\n\s*\r?\n");
            var currentChunk = new StringBuilder();
            var chunkIndex = 0;

            void SaveChunk()
            {
                var content = currentChunk.ToString().Trim();

                if (string.IsNullOrWhiteSpace(content))
                    return;

                allChunks.Add(new DocumentChunk
                {
                    Id = $"{document.Id}-{chunkIndex}",
                    DocumentId = document.Id,
                    FileName = document.FileName,
                    ChunkIndex = chunkIndex,
                    Content = content
                });

                chunkIndex++;
            }

            foreach (var paragraph in paragraphs)
            {
                var text = paragraph.Trim();

                if (string.IsNullOrWhiteSpace(text))
                    continue;

                if (text.Length > _maxChunkSize)
                {
                    SaveChunk();
                    currentChunk.Clear();

                    var start = 0;

                    while (start < text.Length)
                    {
                        var length = Math.Min(
                            _maxChunkSize,
                            text.Length - start);

                        currentChunk.Append(
                            text.Substring(start, length));

                        SaveChunk();
                        currentChunk.Clear();

                        if (start + length >= text.Length)
                            break;

                        start += length - _overlapSize;
                    }

                    continue;
                }

                var additionalLength = text.Length +
                    (currentChunk.Length > 0 ? 2 : 0);

                if (currentChunk.Length + additionalLength >
                    _maxChunkSize)
                {
                    var previousContent = currentChunk.ToString();

                    SaveChunk();
                    currentChunk.Clear();

                    if (_overlapSize > 0)
                    {
                        var overlap = previousContent[
                            Math.Max(
                                0,
                                previousContent.Length - _overlapSize)..];

                        currentChunk.Append(overlap.TrimStart());
                        currentChunk.AppendLine();
                    }
                }

                if (currentChunk.Length > 0)
                    currentChunk.AppendLine();

                currentChunk.Append(text);
            }

            SaveChunk();
        }

        return allChunks;
    }
}

