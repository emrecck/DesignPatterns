namespace DecoratorDesignPattern;

public class ExternalLLMClient : ILLMClient
{
    public Task<CompletionResponse> CompleteAsync(CompletionRequest request, CancellationToken cancellationToken)
    {
        // calculate a probability to throw an exception to simulate a failure in the external LLM API
        Random random = new Random();
        double failureProbability = 0.1; // 10% chance of failure
        if (random.NextDouble() < failureProbability)
        {
            throw new Exception("External LLM API failure");
        }

        // calculate a probability to simulate a sleeping in the external LLM API
        double sleepProbability = 0.1; // 10% chance of sleeping
        if (random.NextDouble() < sleepProbability)
        {
            Task.Delay(5000); // sleep for 5 seconds
        }

        // Simulate calling an external LLM API and returning a response
        return Task.FromResult(new CompletionResponse
        {
            Content = $"Response from LLM for prompt: {request.Prompt}",
            TokensUsed = 0,
            IsFromCache = false,
            AttemptCount = 1
        });
    }
}
