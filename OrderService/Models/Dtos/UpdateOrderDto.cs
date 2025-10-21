using OrderService.Models.DomainModels;
using SharedLib;

namespace OrderService.Models.Dtos
{
    public class UpdateOrderDto
    {
        public string OrderNr { get; set; } = "";
        public string OrderStatus { get; set; } = "";
        public List<UpdateOrderRowDto> OrderRows { get; set; } = new();   
    
    }
}
