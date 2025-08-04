using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;

namespace GathernessProject.CustomeMiddlewares;

public class CustomExcepHandlerMiddleware
{
    private readonly RequestDelegate _next;

    public CustomExcepHandlerMiddleware(RequestDelegate next)
    {
        _next = next;
    }
    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (Exception e)
        {
            context.Response.StatusCode = StatusCodes.Status500InternalServerError;
            context.Response.ContentType = "application/json";
            await context.Response.WriteAsync(JsonConvert.SerializeObject(e.Message ?? string.Empty));

        }
    }
}

public static class CustomMiddleware
{
    public static IApplicationBuilder ExceptionHandlingCustomeMiddleware(this IApplicationBuilder builder)
    {
        return builder.UseMiddleware<CustomExcepHandlerMiddleware>();
    }
}

    
