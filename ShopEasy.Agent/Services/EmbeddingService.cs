using OpenAI.Embeddings;

namespace ShopEasy.Agent.Services;

public sealed class EmbeddingService
{
    private readonly EmbeddingClient _embeddingClient;

    public EmbeddingService(string apiKey, string model)
    {
        _embeddingClient = new EmbeddingClient(model, apiKey);
    }

    public async Task<float[]> GenerateEmbeddingAsync(string text)
    {
        var embedding = await _embeddingClient.GenerateEmbeddingAsync(text);
        return embedding.Value.ToFloats().ToArray();
    }
}
