using Microsoft.AspNetCore.Cryptography.KeyDerivation;
using Microsoft.Extensions.Caching.Memory;
using System.Collections.Concurrent;
using System.Security.Cryptography;

namespace DecoratorDesignPattern.Decoraters;

public class RateLimitExceededException(string tenantId)
    : Exception($"Tenant '{tenantId}' için 10 saniyelik istek kotası (3 istek) aşıldı.");

public class RateLimitedExternalLLMClient(ILLMClient innerClient) : ILLMClient
{
    private const int MaxRequestsPerWindow = 3;
    private static readonly TimeSpan WindowDuration = TimeSpan.FromSeconds(10);

    // Scoped yaşam döngülerinde bile kota durumunun korunması için static ConcurrentDictionary
    private static readonly ConcurrentDictionary<string, TenantQuotaState> _tenantStates = new();

    public async Task<CompletionResponse> CompleteAsync(
        CompletionRequest request, CancellationToken cancellationToken)
    {

        var state = _tenantStates.GetOrAdd(request.TenantId, _ => new TenantQuotaState());

        // Aynı anda yalnızca 1 thread bu tenant'ın zaman kuyruğunu okuyup güncelleyebilir
        await state.Lock.WaitAsync(cancellationToken);
        try
        {
            var now = DateTimeOffset.UtcNow;

            // 10 saniyeden eski istek kayıtlarını kuyruktan temizle (Sliding Window)
            while (state.RequestTimestamps.Count > 0 && now - state.RequestTimestamps.Peek() > WindowDuration)
            {
                state.RequestTimestamps.Dequeue();
            }

            if (state.RequestTimestamps.Count >= MaxRequestsPerWindow)
            {
                throw new RateLimitExceededException(request.TenantId);
            }

            state.RequestTimestamps.Enqueue(now);
        }
        finally
        {
            // Hata fırlatılsa bile kilidin mutlaka serbest bırakılması gerekir
            state.Lock.Release();
        }

        // Kilit serbest bırakıldıktan sonra dış çağrıyı paralel olarak yürüt
        return await innerClient.CompleteAsync(request, cancellationToken);
    }

    private sealed class TenantQuotaState
    {
        public SemaphoreSlim Lock { get; } = new(1, 1);
        public Queue<DateTimeOffset> RequestTimestamps { get; } = new();
    }
}
