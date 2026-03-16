using Microsoft.AspNetCore.Http;
using System.Threading.Tasks;
using System;

namespace StudentManagementSystem.Middleware
{
    public class RequestLoggingMiddleware
    {
        private readonly RequestDelegate _next;

        public RequestLoggingMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task Invoke(HttpContext context)
        {
            var url = context.Request.Path;
            Console.WriteLine($"[Request URL]: {url}");

            await _next(context);
        }
    }
}
