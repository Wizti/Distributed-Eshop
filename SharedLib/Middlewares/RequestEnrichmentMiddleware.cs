using Microsoft.AspNetCore.Http;
using Serilog;
using Serilog.Context;

namespace SharedLib.Middlewares
{

    public static class CorrelationHeaders
    {
        public const string RequestId = "X-Request-ID";
        public const string SessionId = "X-Session-ID";
        public const string UserId = "X-User-ID";
        public const string GatewayRequestId = "X-GateWayRequest-ID";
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

            var traceId = context.Request.HttpContext.TraceIdentifier;

            var gatewayId = headers.TryGetValue(CorrelationHeaders.GatewayRequestId, out var gid)
                ? gid.FirstOrDefault()
                : "";

            var requestId = headers.TryGetValue(CorrelationHeaders.RequestId, out var rid)
                ? rid.FirstOrDefault()
                : traceId;            

            var sessionId = headers.TryGetValue(CorrelationHeaders.SessionId, out var sid)
                ? sid.ToString()
                : "NoSession";

            var userId = headers.TryGetValue(CorrelationHeaders.UserId, out var uid)
                ? uid.FirstOrDefault()
                : context.User?.Identity?.Name ?? "Anonymous";

            context.Response.Headers[CorrelationHeaders.RequestId] = requestId;
            context.Response.Headers[CorrelationHeaders.SessionId] = sessionId;
            context.Response.Headers[CorrelationHeaders.UserId] = userId;
            context.Response.Headers[CorrelationHeaders.GatewayRequestId] = gatewayId;

            context.Items[CorrelationHeaders.RequestId] = requestId;
            context.Items[CorrelationHeaders.SessionId] = sessionId;
            context.Items[CorrelationHeaders.UserId] = userId;
            context.Items[CorrelationHeaders.GatewayRequestId] = gatewayId;

            using (LogContext.PushProperty("RequestId", requestId))
            using (LogContext.PushProperty("SessionId", sessionId))
            using (LogContext.PushProperty("UserId", userId))
            using (LogContext.PushProperty("GatewayRequestId", gatewayId))
            {
                await _next(context);
            }
        }
    }
}
