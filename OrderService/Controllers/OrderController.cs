using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OrderService.Models.Dtos;
using OrderService.Services;

namespace OrderService.Controllers
{
    [Route("api/orders")]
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
            catch(ArgumentException ex)
            {
                return BadRequest(ex.Message);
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

        [HttpGet("customer/{userId}")]
        public async Task<IActionResult> GetOrdersByUserId(string userId)
        {
            try
            {
                
                var orders = await _service.GetOrdersByUserId(userId);
                
                return Ok(orders);
            }
            catch (ArgumentException e)
            {
                return BadRequest(e.Message);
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
                await _service.CreateOrder(dto);
                //return CreatedAtAction(nameof(GetOrderByOrderNumber), new { orderNumber = createdOrder.OrderNumber }, createdOrder);
                return NoContent();
            }
            catch (DbUpdateException ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, "Something went wrong when trying to place order.");
            }
            catch (ArgumentException ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, $"An unexpected error has occurred: {ex.Message}.");
            }
        }

        [HttpPatch("{orderNumber}/status")]
        public async Task<IActionResult> UpdateOrderStatus(string orderNumber, [FromBody] string status)
        {
            try
            {
                var result = await _service.UpdateOrderStatus(orderNumber, status);
                if(result == false)
                {
                    return BadRequest("Not a valid status");
                }

                return NoContent();
            }            
            catch(Exception e)
            {
                return BadRequest(e.Message);
            }
        }

    }
}
