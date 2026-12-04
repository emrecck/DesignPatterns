using DecoratorDesignPattern;
using DecoratorDesignPattern.Decoraters;

var builder = Host.CreateApplicationBuilder(args);
builder.Services.AddHostedService<Worker>();

builder.Services.AddScoped<ILLMClient, ExternalLLMClient>();
// 2. İçten dışa doğru sarmalama (Retry -> RateLimit -> Cache)
builder.Services.Decorate<ILLMClient, RetryExternalLLMClient>();
builder.Services.Decorate<ILLMClient, RateLimitedExternalLLMClient>();
builder.Services.Decorate<ILLMClient, CachedExternalLLMClient>();

var host = builder.Build();
host.Run();
