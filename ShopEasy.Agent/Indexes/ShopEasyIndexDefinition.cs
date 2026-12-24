
using Azure.Search.Documents.Indexes.Models;

namespace ShopEasy.Agent.Indexes;

public static class ShopEasyIndexDefinition
{
    public const string IndexName = "shopeasy-knowledge";

    public static SearchIndex Create()
    {
        var fields = new SearchField[]
        {
            new SearchField("id", SearchFieldDataType.String)
            {
                IsKey = true,
                IsFilterable = true
            },

            new SearchField("documentId", SearchFieldDataType.String)
            {
                IsFilterable = true
            },

            new SearchField("fileName", SearchFieldDataType.String)
            {
                IsFilterable = true,
                IsSearchable = true
            },

            new SearchField("chunkIndex", SearchFieldDataType.Int32)
            {
                IsFilterable = true,
                IsSortable = true
            },

            new SearchField("content", SearchFieldDataType.String)
            {
                IsSearchable = true
            },

           new SearchField("contentVector",SearchFieldDataType.Collection(SearchFieldDataType.Single))
{
    IsSearchable = true,
    IsHidden = false,
    VectorSearchDimensions = 1536,
    VectorSearchProfileName = "shopeasy-vector-profile"
}
        };

        var vectorSearch = new VectorSearch();

        vectorSearch.Algorithms.Add(
            new HnswAlgorithmConfiguration("shopeasy-hnsw"));

        vectorSearch.Profiles.Add(
            new VectorSearchProfile(
                "shopeasy-vector-profile",
                "shopeasy-hnsw"));

        return new SearchIndex(IndexName)
        {
            Fields = fields,
            VectorSearch = vectorSearch
        };
    }
}

