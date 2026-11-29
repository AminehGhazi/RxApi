using Api.Attributes;
using Api.Middlewares;
using Application.Interfaces;
using Domain.Entities;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Options;
using psdAdapter.Extensions;
using System.Diagnostics;
using System.IO;
using System.Text;

namespace Api.Middlewares
{
    public class RequestResponseLoggingMiddleware
    {
        private readonly RequestDelegate _next;

        public RequestResponseLoggingMiddleware(RequestDelegate next)
        {
            _next = next;

        }

        public async Task InvokeAsync(HttpContext context)
        {
            var endpoint = context.GetEndpoint();
            if (endpoint?.Metadata?.GetMetadata<ApiLogAttribute>() != null)
            {
                await _next(context);
                return;
            }
            var logService = context.RequestServices.GetRequiredService<IApiLogService>();
            var stopwatch = Stopwatch.StartNew();
            // 1️⃣ خواندن Request
            string queryString = context.Request.QueryString.Value ?? "";
            string requestBody = "";
            var ip = context.Connection.RemoteIpAddress?.ToString();
            var user = context.User.Identity?.Name ?? "Anonymous";
            var path = context.Request.Path;
            var method = context.Request.Method;
            context.Request.EnableBuffering();
            using (var reader = new StreamReader(context.Request.Body, Encoding.UTF8, leaveOpen: true))
            {
                requestBody = await reader.ReadToEndAsync();
                context.Request.Body.Position = 0;
            }
            // 2️⃣ ذخیره لاگ اولیه
            var log = new ApiLog
            {
                User = user,
                Client = ip,
                Path = path,
                Method = method,
                RequestBody = requestBody,
                Duration = stopwatch.ElapsedMilliseconds,
                QueryString = queryString,
            };
            // 3️⃣ جایگزینی Response تا بعداً بخونیمش
            var originalBodyStream = context.Response.Body;
            using (var responseBody = new MemoryStream())
            {
                context.Response.Body = responseBody;
                await _next(context);
                context.Response.Body.Seek(0, SeekOrigin.Begin);
                string responseText = await new StreamReader(context.Response.Body).ReadToEndAsync();
                context.Response.Body.Seek(0, SeekOrigin.Begin);
                log.StatusCode =context.Response.StatusCode;
                if (context.Response.StatusCode >= 400)
                {
                    context.Response.Body.Seek(0, SeekOrigin.Begin);
                    var errorText = await new StreamReader(context.Response.Body).ReadToEndAsync();
                    if (string.IsNullOrWhiteSpace(errorText))
                    {
                        errorText = context.Response.StatusCode switch
                        {
                            400 => "Bad Request",
                            401 => "Unauthorized",
                            403 => "Forbidden",
                            404 => "Not Found",
                            500 => "Internal Server Error",
                            _ => "Unknown Error"
                        };
                    }
                    log.ErrorText =errorText.ToString();
                }
                log.ResponseBody = responseText;
                logService.SaveLog(log); // ذخیره در دیتابیس
                await responseBody.CopyToAsync(originalBodyStream);
            }
        }
        
    }
}
public static class RequestResponseLoggingMiddlewareExtensions
{
    public static IApplicationBuilder UseRequestResponseLogging(this IApplicationBuilder builder)
    {
        return builder.UseMiddleware<RequestResponseLoggingMiddleware>();
    }
}


