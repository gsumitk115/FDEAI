
using Azure;
using Azure.Search.Documents;
using Azure.Search.Documents.Indexes;

namespace ShopEasy.Agent.AzureSearch;

public static class AzureSearchClientFactory
{
    public static SearchIndexClient CreateIndexClient(string endpoint, string apiKey)
    {
      

        return new SearchIndexClient(new Uri(endpoint), new AzureKeyCredential(apiKey));
    }

    public static SearchClient CreateSearchClient(string endpoint, string apiKey, string indexName)
    {
        return new SearchClient(new Uri(endpoint), indexName, new AzureKeyCredential(apiKey));
    }
}

