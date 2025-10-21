using OrderService.Models.DomainModels;

namespace OrderService.Models.Dtos
{
    public class UpdateOrderDto : IDto<Order, UpdateOrderDto>
    {
        public static UpdateOrderDto FromDomain(Order domain)
        {
            throw new NotImplementedException();
        }
        public Order ToDomain()
        {
            throw new NotImplementedException();
        }
    }
    {
    }
}
