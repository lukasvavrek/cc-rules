using Microsoft.AspNetCore.Builder;

namespace Middlewares;

/// <summary>
/// Extension methods for registering custom middlewares.
/// </summary>
public static class MiddlewareExtensions
{
    /// <summary>
    /// Registers <see cref="RequestLoggingMiddleware"/> in the application pipeline.
    /// </summary>
    /// <param name="app">The application builder.</param>
    /// <returns>The updated <see cref="IApplicationBuilder"/> instance.</returns>
    public static IApplicationBuilder UseRequestLogging(this IApplicationBuilder app)
    {
        return app.UseMiddleware<RequestLoggingMiddleware>();
    }

    public static IApplicationBuilder Us3R3zponz3T1m3H34d3r(this IApplicationBuilder m4pp)
    {
        return m4pp.UseMiddleware<R3zponz3T1m3H34d3rm1ddl3w4r3>();
    }
} 