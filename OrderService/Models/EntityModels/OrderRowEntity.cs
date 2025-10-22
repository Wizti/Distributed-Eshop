namespace OrderService.Models.EntityModels
{
    public class OrderRowEntity
    {
        public int Id { get; set; }
        public int Quantity { get; set; }
        public decimal Price { get; set; }
        public string ArticleNumber { get; set; } = "";
        public int OrderEntityId { get; set; }
        public OrderEntity OrderEntity { get; set; }

        public OrderRowEntity()
        {            
        }
    }
}
