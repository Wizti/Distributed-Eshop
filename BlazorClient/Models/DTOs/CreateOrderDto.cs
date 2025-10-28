using BlazorClient.Models.VMs;

namespace BlazorClient.Models.DTOs
{
    internal class CreateOrderDto
    {
        public string UserId { get; set; } = "";
        public List<CreateOrderRowDto> OrderRows { get; set; } = new();
    }
}