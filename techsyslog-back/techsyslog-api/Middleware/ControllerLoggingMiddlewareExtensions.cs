namespace Techsyslog.Api.Middleware;
public static class ControllerLoggingMiddlewareExtensions
{
    public static IApplicationBuilder UseControllerLogging(this IApplicationBuilder app) =>
        app.UseMiddleware<ControllerLoggingMiddleware>();
}