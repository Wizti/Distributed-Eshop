namespace BlazorClient.Models.VMs
{
    public class CreateOrderVM
    {
        public string UserId { get; set; } = "";
        public List<CreateOrderRowVM> OrderRows { get; set; } = new();
    }
}