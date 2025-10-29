using Microsoft.AspNetCore.Http;
using Serilog.Context;

namespace SharedLib.Middlewares
{

    public static class CorrelationHeaders
    {
        public const string RequestId = "X-Request-ID";
        public const string SessionId = "X-Session-ID";
        public const string UserId = "X-User-ID";
    }
    public class RequestEnrichmentMiddleware
    {
        private readonly RequestDelegate _next;

        public RequestEnrichmentMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            var headers = context.Request.Headers;

            var requestId = headers.TryGetValue(CorrelationHeaders.RequestId, out var rid)
                ? rid.ToString()
                : Guid.NewGuid().ToString();

            var sessionId = headers.TryGetValue(CorrelationHeaders.SessionId, out var sid)
                ? sid.ToString()
                : "NoSession";

            var userId = headers.TryGetValue(CorrelationHeaders.UserId, out var uid)
                ? uid.ToString()
                : context.User?.Identity?.Name ?? "Anonymous";

            context.Response.Headers[CorrelationHeaders.RequestId] = requestId;
            context.Response.Headers[CorrelationHeaders.SessionId] = sessionId;
            context.Response.Headers[CorrelationHeaders.UserId] = userId;

            context.Items[CorrelationHeaders.RequestId] = requestId;
            context.Items[CorrelationHeaders.SessionId] = sessionId;
            context.Items[CorrelationHeaders.UserId] = userId;

            using (LogContext.PushProperty("RequestId", requestId))
            using (LogContext.PushProperty("SessionId", sessionId))
            using (LogContext.PushProperty("UserId", userId))
            {
                await _next(context);
            }
        }
    }
}
