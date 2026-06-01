namespace Techsyslog.Api.Middleware;
public sealed class ControllerLoggingMiddleware(RequestDelegate next, ILogger<ControllerLoggingMiddleware> logger)
{
    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await next(context);
        }
        catch (Exception ex)
        {
            var controller = context.GetRouteValue("controller") as string ?? "Unknown";
            var action = context.GetRouteValue("action") as string ?? "Unknown";

            logger.LogError("[{Controller}][{Action}] Erro: {Message}", controller, action, ex.Message);

            throw;
        }
    }
}