using Microsoft.Extensions.DependencyInjection;

namespace StrategyDesignPattern;

public static class ServiceTool
{
    public static IServiceProvider ServiceProvider { get; set; } = default!;
    public static T? GetKeyedService<T>(IServiceCollection services, string key) where T : class
    {
        ServiceProvider = services.BuildServiceProvider();
        return ServiceProvider.GetRequiredKeyedService<T>(key);
    }
    public static T? GetService<T>(IServiceCollection services) where T : class
    {
        ServiceProvider = services.BuildServiceProvider();
        return ServiceProvider.GetRequiredService<T>();
    }
    public static T? GetService<T>(IServiceCollection services, string key) where T : class
    {
        ServiceProvider = services.BuildServiceProvider();
        return ServiceProvider.GetRequiredKeyedService<T>(key);
    }
}
