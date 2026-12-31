
using Azure.Search.Documents;
using Azure.Search.Documents.Models;
using ShopEasy.Agent.AzureSearch;
using ShopEasy.Agent.Models;

namespace ShopEasy.Agent.Services;

public sealed class AzureSearchIndexingService
{
    private readonly SearchClient _searchClient;

    public AzureSearchIndexingService(string endpoint, string apiKey, string indexName)
    {
        _searchClient = AzureSearchClientFactory.CreateSearchClient(endpoint, apiKey, indexName);
    }

    public async Task IndexChunksAsync(IEnumerable<DocumentChunk> chunks, Func<string, Task<float[]>> generateEmbeddingAsync)
    {
        var searchDocuments = new List<SearchDocument>();
        foreach (var chunk in chunks)
        {
            var vector = await generateEmbeddingAsync(chunk.Content);
            if (vector.Length != 1536)
            {
                throw new InvalidOperationException($"Expected 1536 dimensions, received {vector.Length}");
            }

            var document = new SearchDocument
            {
                ["id"] = chunk.Id,
                ["documentId"] = chunk.DocumentId,
                ["fileName"] = chunk.FileName,
                ["chunkIndex"] = chunk.ChunkIndex,
                ["content"] = chunk.Content,
                ["contentVector"] = new ReadOnlyMemory<float>(vector)
            };
            searchDocuments.Add(document);
        }

        if (searchDocuments.Count == 0)
        {
            Console.WriteLine("No documents to index.");
            return;
        }

        var result = await _searchClient.UploadDocumentsAsync(searchDocuments);

        Console.WriteLine($"Documents submitted: {searchDocuments.Count}");
    }
}

