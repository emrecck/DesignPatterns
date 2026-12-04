namespace DecoratorDesignPattern;

public interface ILLMClient
{
    Task<CompletionResponse> CompleteAsync(CompletionRequest request, CancellationToken cancellationToken);
}
