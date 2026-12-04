namespace DecoratorDesignPattern;

public class CompletionRequest
{
    public string TenantId { get; set; }
    public string ModelName { get; set; }
    public string Prompt { get; set; }
    public float Temperature { get; set; }
}
