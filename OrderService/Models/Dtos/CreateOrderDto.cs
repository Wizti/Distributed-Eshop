using OrderService.Models.DomainModels;

namespace OrderService.Models.Dtos
{
    public class CreateOrderDto
    {
        public string CustomerId { get; set; } = "";
        public List<CreateOrderRowDto> OrderRows { get; set; } = new();
    }
}
