
using Azure.Search.Documents;
using Azure.Search.Documents.Models;
using MCPClient.RAG.AzureSearch;

namespace MCPClient.RAG.Services;

public sealed class RetrievalService
{
    private readonly SearchClient _searchClient;
    private readonly EmbeddingService _embeddingService;

    public RetrievalService(string endpoint, string apiKey, string indexName, EmbeddingService embeddingService)
    {
        _searchClient = AzureSearchClientFactory.CreateSearchClient(endpoint, apiKey, indexName);
        _embeddingService = embeddingService;
    }

    public async Task<List<SearchResult<SearchDocument>>> SearchSimilarChunksAsync(string userQuery, int topK = 3, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(userQuery))
            throw new ArgumentException("User query cannot be empty.", nameof(userQuery));

        if (topK <= 0)
            throw new ArgumentOutOfRangeException(nameof(topK));

        // Step 1: Convert user question into embedding
        var queryVector = await _embeddingService.GenerateEmbeddingAsync(userQuery);

        if (queryVector.Length != 1536)
        {
            throw new InvalidOperationException($"Expected 1536 dimensions, received {queryVector.Length}");
        }

        // Step 2: Configure vector search
        var vectorQuery = new VectorizedQuery(new ReadOnlyMemory<float>(queryVector))
        {
            KNearestNeighborsCount = topK,
            Fields = { "contentVector" }
        };

        // Step 3: Configure search options
        var searchOptions = new SearchOptions
        {
            Size = topK
        };

        searchOptions.Select.Add("id");
        searchOptions.Select.Add("documentId");
        searchOptions.Select.Add("fileName");
        searchOptions.Select.Add("chunkIndex");
        searchOptions.Select.Add("content");

        searchOptions.VectorSearch = new VectorSearchOptions();
        searchOptions.VectorSearch.Queries.Add(vectorQuery);

        // Step 4: Execute vector search
        var response = await _searchClient.SearchAsync<SearchDocument>(
            searchText: null,
            options: searchOptions,
            cancellationToken: cancellationToken);

        // Step 5: Collect relevant chunks
        var results = new List<SearchResult<SearchDocument>>();

        await foreach (var result in response.Value.GetResultsAsync())
        {
            results.Add(result);
        }

        return results;
    }
}
