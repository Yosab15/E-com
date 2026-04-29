using Ecom.API.Helper;
using Microsoft.Extensions.Caching.Memory;
using System.Diagnostics.Metrics;
using System.Net;
using System.Text.Json;

namespace Ecom.API.MiddleWare
{
    public class ExceptionMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly IHostEnvironment _environment;
        private readonly IMemoryCache _memoryCache;
        private readonly TimeSpan _rateLimitWindow = TimeSpan.FromSeconds(10);

        public ExceptionMiddleware(RequestDelegate next, IHostEnvironment environment, IMemoryCache memoryCache)
        {
            _next = next;
            _environment = environment;
            _memoryCache = memoryCache;
        }
        public async Task InvokeAsync(HttpContext context)
        {
            try
            {
                ApplySecurity(context);  



                if (IsRequestAllowed(context) == false)
                {
                    context.Response.StatusCode = (int)HttpStatusCode.TooManyRequests;
                    context.Response.ContentType = "application/json";
                    var response =
                        new ApiExceptions((int)HttpStatusCode.TooManyRequests, "Too many request . please try again later");
                    await context.Response.WriteAsJsonAsync(response);
                }
                await _next(context);
            }
            catch (Exception ex)
            {
                //context.Response.StatusCode = (int)HttpStatusCode.InternalServerError;
                //context.Response.ContentType = "application/json";

                var response = _environment.IsDevelopment() ?
                    new ApiExceptions((int)HttpStatusCode.InternalServerError, ex.Message, ex.StackTrace)
                    : new ApiExceptions((int)HttpStatusCode.InternalServerError, ex.Message);

                var json = JsonSerializer.Serialize(response);
                await context.Response.WriteAsync(json);
            }
        }
        private bool IsRequestAllowed(HttpContext context)
        {

            var ip = context.Connection.RemoteIpAddress.ToString();
            var CachKey = $"Rete:{ip}";
            var dateNow = DateTime.Now;

            var (timeTamp, count) = _memoryCache.GetOrCreate(CachKey, entry =>
            {


                entry.AbsoluteExpirationRelativeToNow = _rateLimitWindow;

                return (timeTamp: dateNow, count: 0);

            });

            if (dateNow - timeTamp < _rateLimitWindow)
            {
                if (count >= 8)
                {

                    return false;
                }
                _memoryCache.Set(CachKey, (timeTamp, count += 1), _rateLimitWindow);
            }
            else
            {
                _memoryCache.Set(CachKey, (timeTamp, count), _rateLimitWindow);
            }
            return true;


        }

        private void ApplySecurity(HttpContext context)
        {
            context.Response.Headers["X-Content-Type-Optionns"] = "nosniff";
            context.Response.Headers["X-Xss-Protection"] = "1;mode=block";
            context.Response.Headers["X-Fram-Options"] = "DENY";
        }

    }
}
