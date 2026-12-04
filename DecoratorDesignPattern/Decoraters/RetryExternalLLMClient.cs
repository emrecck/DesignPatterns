using System;
using System.Collections.Generic;
using System.Text;

namespace DecoratorDesignPattern.Decoraters
{
    public class RetryExternalLLMClient(ILLMClient innerClient) : ILLMClient
    {
        private const int MaxRetryCount = 3;
        private const int BaseDelayMs = 200;

        public async Task<CompletionResponse> CompleteAsync(
            CompletionRequest request, CancellationToken cancellationToken)
        {
            int attempt = 0;

            while (true)
            {
                attempt++;
                try
                {
                    var response = await innerClient.CompleteAsync(request, cancellationToken);
                    response.AttemptCount = attempt;
                    return response;
                }
                catch (Exception ex) when (IsTransient(ex) && attempt <= MaxRetryCount)
                {
                    // 1. deneme hatası -> 200ms, 2. deneme -> 400ms, 3. deneme -> 800ms
                    int delayMs = BaseDelayMs * (int)Math.Pow(2, attempt - 1);
                    Console.WriteLine($"[Retry] Deneme {attempt} başarısız ({ex.Message}). {delayMs}ms bekleniyor...");

                    await Task.Delay(delayMs, cancellationToken);
                }
            }
        }

        private static bool IsTransient(Exception ex)
            => ex is HttpRequestException or TimeoutException;
    }
}
