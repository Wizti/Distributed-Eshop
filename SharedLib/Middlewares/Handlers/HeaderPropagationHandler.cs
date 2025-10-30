
using Microsoft.AspNetCore.Http;

namespace SharedLib.Middlewares.Handlers
{
    public class HeaderPropagationHandler : DelegatingHandler
    {
        private readonly IHttpContextAccessor _contextAccessor;

        public HeaderPropagationHandler(IHttpContextAccessor contextAccessor)
        {
            _contextAccessor = contextAccessor;
        }

        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            var context = _contextAccessor.HttpContext;
            if (context == null)
                return base.SendAsync(request, cancellationToken);

            foreach (var header in new[]
            {
                CorrelationHeaders.RequestId,
                CorrelationHeaders.SessionId,
                CorrelationHeaders.UserId,
                CorrelationHeaders.GatewayRequestId})                
            {                
                if (context.Request.Headers.TryGetValue(header, out var value))
                {                    
                    request.Headers.TryAddWithoutValidation(header, value.ToString());
                }
            }

            return base.SendAsync(request, cancellationToken);
        }
    }
}
