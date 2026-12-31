using Azure.Search.Documents;
using Azure.Search.Documents.Models;
using ShopEasy.Agent.AzureSearch;
using ShopEasy.Agent.Configuration;

namespace ShopEasy.Agent.Services;

public sealed class RetrievalService
{
    private readonly SearchClient _searchClient;
    private readonly EmbeddingService _embeddingService;

    public RetrievalService(AzureSearchOptions options, EmbeddingService embeddingService)
    {
        _searchClient = AzureSearchClientFactory.CreateSearchClient(options.Endpoint, options.ApiKey, options.IndexName);
        _embeddingService = embeddingService;
    }

    public async Task<List<SearchResult<SearchDocument>>> SearchSimilarChunksAsync(string userQuery, int topK = 3, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(userQuery))
            throw new ArgumentException("User query cannot be empty.", nameof(userQuery));

        if (topK <= 0)
            throw new ArgumentOutOfRangeException(nameof(topK));

        var queryVector = await _embeddingService.GenerateEmbeddingAsync(userQuery);

        if (queryVector.Length != 1536)
            throw new InvalidOperationException($"Expected 1536 dimensions, received {queryVector.Length}");

        var vectorQuery = new VectorizedQuery(new ReadOnlyMemory<float>(queryVector))
        {
            KNearestNeighborsCount = topK,
            Fields = { "contentVector" }
        };

        var searchOptions = new SearchOptions { Size = topK };
        searchOptions.Select.Add("id");
        searchOptions.Select.Add("documentId");
        searchOptions.Select.Add("fileName");
        searchOptions.Select.Add("chunkIndex");
        searchOptions.Select.Add("content");
        searchOptions.VectorSearch = new VectorSearchOptions();
        searchOptions.VectorSearch.Queries.Add(vectorQuery);

        var response = await _searchClient.SearchAsync<SearchDocument>(null, searchOptions, cancellationToken);
        var results = new List<SearchResult<SearchDocument>>();
        await foreach (var result in response.Value.GetResultsAsync())
            results.Add(result);

        return results;
    }
}
