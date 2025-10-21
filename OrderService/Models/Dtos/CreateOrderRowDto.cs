using OrderService.Models.DomainModels;
using SharedLib;

namespace OrderService.Models.Dtos
{
    public class CreateOrderRowDto 
    {
        public string ArtNumber { get; set; } = "";
        public int Amount { get; set; }

        public (ArticleNumber, Quantity) ToValueObjects()
        {
            return (
                ArticleNumber.FromExisting(ArtNumber),
                Quantity.Create(Amount)
                );
        }


    }
}
