using OrderService.Models.DomainModels;

namespace OrderService.Models.Dtos
{
    public class OrderDto : IDto<Order, OrderDto>
    {
        public static OrderDto FromDomain(Order domain)
        {
            throw new NotImplementedException();
        }

        public Order ToDomain()
        {
            throw new NotImplementedException();
        }
    }
}
