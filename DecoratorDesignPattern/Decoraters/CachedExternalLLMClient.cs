using Microsoft.AspNetCore.Cryptography.KeyDerivation;
using Microsoft.Extensions.Caching.Memory;
using System.Security.Cryptography;
using System.Text;

namespace DecoratorDesignPattern.Decoraters;

public class CachedExternalLLMClient(ILLMClient innerClient, IMemoryCache cache) : ILLMClient
{
    public async Task<CompletionResponse> CompleteAsync(
        CompletionRequest request, CancellationToken cancellationToken)
    {
        // Yalnızca deterministik (Temperature == 0) istekler önbelleğe alınır
        if (request.Temperature != 0)
            return await innerClient.CompleteAsync(request, cancellationToken);

        string cacheKey = ComputeDeterministicKey(request.ModelName, request.Prompt);

        if (cache.TryGetValue(cacheKey, out CompletionResponse? cachedResponse) && cachedResponse is not null)
        {
            return new CompletionResponse
            {
                Content = cachedResponse.Content,
                TokensUsed = cachedResponse.TokensUsed,
                IsFromCache = true,
                AttemptCount = 0
            };
        }

        var response = await innerClient.CompleteAsync(request, cancellationToken);

        cache.Set(cacheKey, response, TimeSpan.FromMinutes(5));
        return response;
    }

    private static string ComputeDeterministicKey(string modelName, string prompt)
    {
        var rawBytes = Encoding.UTF8.GetBytes($"{modelName}:{prompt}");
        var hashBytes = SHA256.HashData(rawBytes);
        return $"llm_cache:{Convert.ToHexString(hashBytes)}";
    }
}
