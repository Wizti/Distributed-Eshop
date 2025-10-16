using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using StockService.Services;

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
    }
}
