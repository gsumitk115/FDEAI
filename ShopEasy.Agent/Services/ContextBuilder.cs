
using System.Text;
using Azure.Search.Documents.Models;

namespace ShopEasy.Agent.Services;

public sealed class ContextBuilder
{
    public string BuildContext(IEnumerable<SearchResult<SearchDocument>> searchResults)
    {
        var contextBuilder = new StringBuilder();
        foreach (var result in searchResults)
        {
            var document = result.Document;
            var fileName = GetValue(document, "fileName");
            var chunkIndex = GetValue(document, "chunkIndex");
            var content = GetValue(document, "content");

            if (string.IsNullOrWhiteSpace(content))
                continue;

            contextBuilder.AppendLine($"Source: {fileName}");
            contextBuilder.AppendLine($"Chunk: {chunkIndex}");
            contextBuilder.AppendLine($"Relevance Score: {result.Score:F4}");
            contextBuilder.AppendLine("Content:");

            contextBuilder.AppendLine(content);
            contextBuilder.AppendLine();
            contextBuilder.AppendLine("------------------------------");
            contextBuilder.AppendLine();
        }

        if (contextBuilder.Length == 0)
        {
            return "No relevant information found in the knowledge base.";
        }

        return contextBuilder.ToString();
    }

    private static string GetValue(SearchDocument document,string fieldName)
    {
        if (!document.TryGetValue(fieldName, out var value) ||
            value is null)
        {
            return string.Empty;
        }

        return Convert.ToString(value) ?? string.Empty;
    }
}

