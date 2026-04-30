using Microsoft.AspNetCore.ResponseCompression;
using System.IO.Compression;

namespace IdentityFold.Api.Extensions;

public static class PerformanceExtensions
{
    public static IServiceCollection AddPerformanceOptimizations(this IServiceCollection services)
    {
        // Add response compression
        services.AddResponseCompression(options =>
        {
            options.EnableForHttps = true;
            options.Providers.Add<BrotliCompressionProvider>();
            options.Providers.Add<GzipCompressionProvider>();
        });

        services.Configure<BrotliCompressionProviderOptions>(options =>
        {
            options.Level = CompressionLevel.Fastest;
        });

        services.Configure<GzipCompressionProviderOptions>(options =>
        {
            options.Level = CompressionLevel.SmallestSize;
        });

        // Add response caching
        services.AddResponseCaching();

        // Add memory cache
        services.AddMemoryCache();

        return services;
    }

    public static IApplicationBuilder UsePerformanceOptimizations(this IApplicationBuilder app)
    {
        app.UseResponseCompression();
        app.UseResponseCaching();

        return app;
    }
}
