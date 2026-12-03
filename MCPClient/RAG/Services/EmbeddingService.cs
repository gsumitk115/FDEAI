
using OpenAI.Embeddings;

namespace MCPClient.RAG.Services;

public sealed class EmbeddingService
{
    private readonly EmbeddingClient _embeddingClient;

    public EmbeddingService(string apiKey)
    {
        _embeddingClient = new EmbeddingClient("text-embedding-3-small",apiKey);
    }

    public async Task<float[]> GenerateEmbeddingAsync(string text)
    {
        var embedding = await _embeddingClient.GenerateEmbeddingAsync(text);
        return embedding.Value.ToFloats().ToArray();
    }
}
