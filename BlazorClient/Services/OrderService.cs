using BlazorClient.Models.DTOs;
using BlazorClient.Models.VMs;
using BlazorClient.Services.Base;
using SharedLib;
using System.Net.Http.Json;

namespace BlazorClient.Services
{
    public class OrderService : IOrderService
    {
        private readonly IClient _client;

        public OrderService(IClient client)
        {
            _client = client;
        }
        
        public async Task<OrderVM> GetOrderByOrderNumber(string orderNumber)
        {
            var response =  await _client.GetAsync($"api/orders/{orderNumber}");

            if (!response.IsSuccessStatusCode)
            {
                throw new Exception($"Could not retrieve order with order number {orderNumber}.");
            }

            var dto = await response.Content.ReadFromJsonAsync<OrderDto>();

            var orderVM = dto != null ? new OrderVM
            {
                OrderNumber = dto.OrderNumber,
                UserId = dto.UserId,
                TotalPrice = dto.TotalPrice,
                OrderStatus = dto.OrderStatus,
                CreatedAt = dto.CreatedAt,
                UpdatedAt = dto.UpdatedAt,
                OrderRows = dto.OrderRows.Select(or => new OrderRowVM
                {
                    ArticleNumber = or.ArticleNumber,
                    Quantity = or.Quantity,
                    Price = or.Price
                }).ToList()
            } : new OrderVM();

            return orderVM;
        }

        public async Task<List<OrderListVM>> GetAllOrders()
        {
            var response = await _client.GetAsync("api/orders");

            if(!response.IsSuccessStatusCode)
            {
                throw new Exception("Could not retrieve orders.");
            }

            var dto = await response.Content.ReadFromJsonAsync<List<OrderDto>>();

            var orderListVMs = dto != null ? dto.Select(o => new OrderListVM
            {
                OrderNumber = o.OrderNumber,
                UserId = o.UserId,
                TotalPrice = o.TotalPrice,
                OrderStatus = o.OrderStatus,
                CreatedAt = o.CreatedAt,
                UpdatedAt = o.UpdatedAt
            }).ToList() : new List<OrderListVM>();

            return orderListVMs;
        }

        public async Task<List<OrderListVM>> GetOrdersByUserId(string userId)
        {
            var response = await _client.GetAsync($"api/orders/customer/{userId}");
            if (!response.IsSuccessStatusCode)
            {
                throw new Exception($"Could not retrieve orders for user with ID {userId}.");
            }
            var dto = await response.Content.ReadFromJsonAsync<List<OrderDto>>();
            var orderListVMs = dto != null ? dto.Select(o => new OrderListVM
            {
                OrderNumber = o.OrderNumber,
                UserId = o.UserId,
                TotalPrice = o.TotalPrice,
                OrderStatus = o.OrderStatus,
                CreatedAt = o.CreatedAt,
                UpdatedAt = o.UpdatedAt
            }).ToList() : new List<OrderListVM>();
            return orderListVMs;
        }

        public async Task CreateOrder(CreateOrderVM createOrderVM)
        {
            var dto = new CreateOrderDto
            {
                UserId = createOrderVM.UserId,
                OrderRows = createOrderVM.OrderRows.Select(or => new CreateOrderRowDto
                {
                    ArtNumber = or.ArtNumber,
                    Amount = or.Amount
                }).ToList()
            };

            var response = await _client.PostAsync("api/orders", dto);

            if (!response.IsSuccessStatusCode)
            {
                throw new Exception("Could not create order.");
            }
        }

        public async Task UpdateOrderStatus(string orderNumber, string newStatus)
        {
            var response = await _client.PutAsync($"api/orders/{orderNumber}/status", newStatus);

            if (!response.IsSuccessStatusCode)
            {
                throw new Exception($"Could not update status for order with order number {orderNumber}.");
            }
        }

        public async Task GetOrdersByCustomerId(string userId)
        {
            var response = await _client.GetAsync($"api/orders/customer/{userId}");
            if (!response.IsSuccessStatusCode)
            {
                throw new Exception($"Could not find orders for customer {userId}.");
            }
        }
    }
}
