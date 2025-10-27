using BlazorClient.Services.Base;

namespace BlazorClient.Services
{
    public class OrderService : IOrderService
    {
        private readonly IClient _client;

        public OrderService(IClient client)
        {
            _client = client;
        }        
    }
}
