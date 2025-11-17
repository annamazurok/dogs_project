using Microsoft.AspNetCore.RateLimiting;

namespace Api.Modules;

public static class RateLimitingModule
{
    public static IServiceCollection AddRateLimitingModule(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var limit = configuration.GetValue<int>("RateLimiting:RequestsPerSecond", 10);

        services.AddRateLimiter(options =>
        {
            options.AddFixedWindowLimiter("default", limiterOptions =>
            {
                limiterOptions.PermitLimit = limit;
                limiterOptions.Window = TimeSpan.FromSeconds(1);
                limiterOptions.QueueLimit = 0;
            });
        });

        return services;
    }

    public static IApplicationBuilder UseRateLimitingModule(this IApplicationBuilder app)
    {
        app.UseRateLimiter();
        return app;
    }
}