using OrderService.Models.DomainModels;
using SharedLib;

namespace OrderService.Models.Dtos
{
    public class UpdateOrderDto
    {
        public List<UpdateOrderRowDto> OrderRows { get; set; } = new();   
    
    }
}
