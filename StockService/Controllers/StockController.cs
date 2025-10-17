using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SharedLib;
using StockService.Models.DomainModels;
using StockService.Models.Dtos;
using StockService.Services;
using System.Net;

namespace StockService.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StockController : ControllerBase
    {
        private readonly IStockAppService _stockService;

        public StockController(IStockAppService stockService)
        {
            _stockService = stockService;
        }

        // GET: api/Stock
        [HttpGet]
        public async Task<ActionResult<List<StockListDto>>> GetAll()
        {
            var response = await _stockService.ListAvailableStockAsync();

            return Ok(response);
        }

        // GET: api/Stock/{id}
        [HttpGet("{articleNumber}")]
        public async Task<ActionResult<StockDto>> GetByArticleNumber(string articleNumber)
        {
            return Ok("Stock Service is running.");
        }

        // PATCH: api/Stock/{id}/increase
        [HttpPatch("{articleNumber}/increase")]
        public async Task<IActionResult> Increase(string articleNumber, [FromBody] ChangeStockDto dto)
        {
            return Ok("Stock Service is running.");
        }

        // PATCH: api/Stock/{id}/decrease
        [HttpPatch("{articleNumber}/decrease")]
        public async Task<IActionResult> Decrease(string articleNumber, [FromBody] ChangeStockDto dto)
        {
            return Ok("Stock Service is running.");
        }

        // POST: api/Stock
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateStockDto dto)
        {
            return Ok("Stock Service is running.");
        }
    }
}
