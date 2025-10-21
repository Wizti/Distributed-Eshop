using Microsoft.AspNetCore.Mvc;
using OrderService.Models.Dtos;
using OrderService.Services;

namespace OrderService.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OrderController : ControllerBase
    {
        private readonly IOrderAppService _service;

        public OrderController(IOrderAppService service)
        {
            _service = service;
        }

        // GET: api/Order/{orderNumber}
        [HttpGet("{orderNumber}")]
        public async Task<IActionResult> GetOrderByOrderNumber(string orderNumber)
        {
            try
            {
                var order = await _service.FindOrderByOrderNumber(orderNumber);

                if (order == null)
                {
                    return NotFound($"Order with order number {orderNumber} not found.");
                }
                return Ok(order);
            }
            catch (Exception)
            {
                throw;
            }            
        }

        // GET: api/Order
        [HttpGet]
        public async Task<IActionResult> GetAllOrders()
        {
            try
            {
                var orders = await _service.GetAllOrders();
                return Ok(orders);
            }
            catch (Exception)
            {
                throw;
            }
        }

        [HttpGet("customer/{customerId}")]
        public async Task<IActionResult> GetOrdersByCustomerId(string customerId)
        {
            try
            {
                var orders = await _service.GetOrdersByCustomerId(customerId);
                return Ok(orders);
            }
            catch (Exception)
            {
                throw;
            }
        }

        // POST: api/Order
        [HttpPost]
        public async Task<IActionResult> CreateOrder([FromBody] CreateOrderDto dto)
        {
            try
            {
                var createdOrder = await _service.CreateOrder(dto);
                return CreatedAtAction(nameof(GetOrderByOrderNumber), new { orderNumber = createdOrder.OrderNumber }, createdOrder);
            }
            catch (Exception)
            {
                throw;
            }
        }

        // PUT: api/Order/{orderNumber}
        [HttpPut("{orderNumber}")]
        public async Task<IActionResult> UpdateOrder(string orderNumber, [FromBody] UpdateOrderDto dto)
        {
            try
            {
                if (orderNumber != dto.OrderNr)
                {
                    return BadRequest("Order number in the URL does not match the order number in the body.");
                }

                await _service.UpdateOrder(dto);

                return NoContent();

            }
            catch (Exception)
            {
                throw;
            }
        }

        [HttpPatch("{orderNumber}/status")]
        public async Task<IActionResult> UpdateOrderStatus(string orderNumber, [FromBody] string status)
        {
            try
            {

                if (orderNumber != dto.OrderNr)
                {
                    return BadRequest("Order number in the URL does not match the order number in the body.");
                }
                await _service.UpdateOrder(dto);
                return NoContent();
            }
            catch (Exception)
            {
                throw;
            }
        }

    }
}
