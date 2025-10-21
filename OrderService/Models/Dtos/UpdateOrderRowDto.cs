using OrderService.Models.DomainModels;
using SharedLib;
using System.Reflection.Metadata.Ecma335;

namespace OrderService.Models.Dtos
{
    public class UpdateOrderRowDto : IDto<OrderRow, UpdateOrderRowDto>
    {
        public string ArtNumber { get; set; } = "";
        public int Amount { get; set; }
        public decimal Price { get; set; }

        public static UpdateOrderRowDto FromDomain(OrderRow domain)
        {
            return new UpdateOrderRowDto
            {
                ArtNumber = domain.ArticleNumber.Value,
                Amount = domain.Quantity.Value,
                Price = domain.Price.Value
            };
        }

        public OrderRow ToDomain()
        {
            return OrderRow.Create(
            
                ArticleNumber.FromExisting(this.ArtNumber),                
                Money.Create(this.Price),
                Quantity.Create(this.Amount));            
        }
    }
}
