// write a simple middleware class implementation Imiddleware that logs the request path to the console
namespace DotnetSingletonScoped;

public class CustomMiddleware(
    RequestDelegate next
    // Can not inject service directly to singleton middleware
    // ICustomService customService
    )
{
    public async Task InvokeAsync(HttpContext context,
        // Can inject scoped service here
        ICustomService customService)
    {
        Console.WriteLine($"Request Path: {context.Request.Path}");
        Console.WriteLine($"Custom service ID: {customService.GetOperationID()}");
        await next(context);
    }
}