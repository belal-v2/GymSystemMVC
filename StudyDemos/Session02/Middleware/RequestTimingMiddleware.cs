using System.Diagnostics;

namespace GymSystem.CustomMiddleware
{
    public class RequestTimingMiddleware
    {
        private readonly RequestDelegate next;
        public RequestTimingMiddleware(RequestDelegate next)
        {
            this.next = next;
        }
        public async Task InvokeAsync(HttpContext context)
        {
            var watch = Stopwatch.StartNew();
            await next(context);
            watch.Stop();
            Console.WriteLine($"{context.Request.Path}: {watch.ElapsedMilliseconds} ms");
        }
    }
    public static class RequestTimingMiddlewareBuiltIn
    {
        public static IApplicationBuilder UseRequestTiming(this IApplicationBuilder builder)
        {
            return builder.UseMiddleware<RequestTimingMiddleware>();
        }
    }
}
