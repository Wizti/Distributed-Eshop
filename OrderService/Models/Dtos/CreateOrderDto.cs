using OrderService.Models.DomainModels;

namespace OrderService.Models.Dtos
{
    public class CreateOrderDto : IDto<Order, CreateOrderDto>
    {
        public static CreateOrderDto FromDomain(Order domain)
        {
            throw new NotImplementedException();
        }

        public Order ToDomain()
        {
            throw new NotImplementedException();
        }
    }
}
