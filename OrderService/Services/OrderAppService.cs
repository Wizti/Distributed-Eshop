using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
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
        private readonly ILogger<OrderAppService> _logger;

        public OrderAppService(IOrderRepository repository, IOrderApiClient client, ILogger<OrderAppService> logger)
        {
            _repository = repository;
            _client = client;
            _logger = logger;
        }

        public async Task CreateOrder(CreateOrderDto dto)
        {
            var productListDto = new ProductListDto
            {
                ArticleNumbers = dto.OrderRows.Select(or => or.ArtNumber).ToList()
            };

            _logger.LogInformation("FETCHING STOCK QUANTITY...");
            var totalStockDtos = await _client.GetStockQuantityForProducts(productListDto);
            if (totalStockDtos == null) return;

            var stockStatus = StockStatusOptions.Available;
            foreach (var stock in totalStockDtos.Stocks)
            {
                var orderAmount = dto.OrderRows.FirstOrDefault(or => or.ArtNumber == stock.ArtNumber)!.Amount;
                if (orderAmount > stock.Amount)
                {
                    stockStatus = StockStatusOptions.OutOfStock;
                    break;
                }
            }

            _logger.LogInformation("FETCHING PRODUCT PRICES...");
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

                int maxRetries = 3;
                var userId = UserId.FromExisting(dto.UserId);
                for (int i = 0; i < maxRetries; i++)
                {
                    try
                    {
                        var order = Order.Create(userId, orderRows, OrderNumber.CreateNew());
                        _logger.LogInformation("Attempting to save order in database... Attempt {AttemptNumber} for OrderNumber {OrderNumber}", i + 1, order.OrderNumber.Value);
                        await _repository.SaveOrder(order);
                    }
                    catch (DbUpdateException)
                    {
                        if (i == maxRetries - 1)
                        {
                            _logger.LogError("Failed to place order after several retries. Aborting...");
                            throw;
                        }
                        _logger.LogWarning("Duplicate OrderNumber detected. Retrying...");
                        continue;
                    }
                    break;
                }

                var stockDtos = new StockListDto
                {
                    Stocks = dto.OrderRows
                        .Select(or => new StockDto { Amount = or.Amount, ArtNumber = or.ArtNumber })
                        .ToList()
                };

                _logger.LogInformation("UPDATING STOCK LEVELS...");
                await _client.DecreaseStockQuantities(stockDtos);

                var notificationDto = new NotificationDto
                {
                    UserId = dto.UserId,
                    Message = "Your order has been placed."
                };
                _logger.LogInformation("SENDING ORDER CONFIRMATION NOTIFICATION...");
                await _client.SendOrderConfirmationToCustomer(notificationDto);
            }
            else
            {
                var notificationDto = new NotificationDto
                {
                    UserId = dto.UserId,
                    Message = "One or more products do not have enough articles in stock."
                };
                _logger.LogInformation("SENDING ORDER REJECTION NOTIFICATION...");
                await _client.SendOrderConfirmationToCustomer(notificationDto);
            }
        }

        public async Task<OrderDto?> FindOrderByOrderNumber(string orderNumber)
        {
            var order = await _repository.FindOrderByOrderNumber(OrderNumber.FromExisting(orderNumber));

            return order is null ? null : OrderDto.FromDomain(order);
        }

        public async Task<List<OrderDto>> GetAllOrders()
        {
            var orders = await _repository.GetAllOrders();

            return orders.Select(OrderDto.FromDomain).ToList();
        }

        public async Task<List<OrderDto>> GetOrdersByUserId(string userId)
        {
            var orders = await _repository.GetOrdersByUserId(UserId.FromExisting(userId));

            return orders.Select(OrderDto.FromDomain).ToList();
        }

        public async Task<bool> UpdateOrderStatus(string orderNumber, string status)
        {
            var order = await _repository.FindOrderByOrderNumber(OrderNumber.FromExisting(orderNumber));
            if (order == null)
            {
                throw new Exception("Order not found");
            }

            if (OrderStatusOptions.CheckIfValidStatus(status))
            {
                order.UpdateOrderStatus(OrderStatusOptions.FromString(status));
                await _repository.SaveOrder(order);
                return true;
            }
            return false;
        }
    }
}
