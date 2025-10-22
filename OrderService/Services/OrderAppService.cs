using OrderService.Data;
using OrderService.Models.DomainModels;
using OrderService.Models.Dtos;
using OrderService.Models.DTOs;
using OrderService.Records;
using OrderService.Services.HttpClients;
using SharedLib;

namespace OrderService.Services
{
    public class OrderAppService : IOrderAppService
    {
        private readonly IOrderRepository _repository;
        private readonly IOrderApiClient _client;

        public OrderAppService(IOrderRepository repository, IOrderApiClient client)
        {
            _repository = repository;
            _client = client;
        }

        public async Task CreateOrder(CreateOrderDto dto)
        {
            var productListDto = new ProductListDto
            {
                ArticleNumbers = dto.OrderRows.Select(or => or.ArtNumber).ToList()
            };
            var totalStockDtos = await _client.GetStockQuantityForProducts(productListDto);
            if (totalStockDtos == null) return;
            var stockStatus = StockStatusOptions.Available;
            foreach(var stock in totalStockDtos.Stocks)
            {
                var orderAmount = dto.OrderRows.FirstOrDefault(or => or.ArtNumber == stock.ArtNumber)!.Amount;
                if (orderAmount > stock.Amount)
                {
                    stockStatus = StockStatusOptions.OutOfStock;
                    break;
                }
            }

            var productPriceDtos = await _client.GetPricesFromProductList(productListDto);

            List<OrderRow> orderRows = new List<OrderRow>();

            foreach (var productDto in productPriceDtos)
            {
                var quantity = dto.OrderRows.FirstOrDefault(or => or.ArtNumber == productDto.ArticleNumber)!.Amount;
                orderRows.Add(OrderRow.Create(
                        ArticleNumber.FromExisting(productDto.ArticleNumber),
                        Money.Create(productDto.Price),
                        Quantity.Create(quantity)
                    ));
            }
            if (stockStatus == StockStatusOptions.Available)
            {
                var order = Order.Create(
                        CustomerId.FromExisting(dto.CustomerId),
                        orderRows
                    );

                await _repository.SaveOrder(order);

                var stockDtos = new StockListDto
                {
                    Stocks = dto.OrderRows
                        .Select(or => new StockDto { Amount = or.Amount, ArtNumber = or.ArtNumber })
                        .ToList()
                };

                await _client.DecreaseStockQuantities(stockDtos);

                var notificationDto = new NotificationDto
                {
                    UserId = dto.CustomerId,
                    Message = "Your order has been placed."
                };
                //await _client.SendOrderConfirmationToCustomer(notificationDto);
            }
            else
            {
                var notificationDto = new NotificationDto
                {
                    UserId = dto.CustomerId,
                    Message = "One or more products do not have enough articles in stock."
                };
                //await _client.SendOrderConfirmationToCustomer(notificationDto);
            }
        }

        public Task<OrderDto?> FindOrderByOrderNumber(string orderNumber)
        {
            throw new NotImplementedException();
        }

        public Task<List<OrderDto>> GetAllOrders()
        {
            throw new NotImplementedException();
        }

        public Task<List<OrderDto>> GetOrdersByCustomerId(string customerId)
        {
            throw new NotImplementedException();
        }
        public Task UpdateOrder(string orderNumber, UpdateOrderDto dto)
        {
            throw new NotImplementedException();
        }

        public Task UpdateOrderStatus(string orderNumber, string status)
        {
            throw new NotImplementedException();
        }
    }
}
