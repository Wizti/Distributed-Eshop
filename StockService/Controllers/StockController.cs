using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SharedLib;
using StockService.Models.DomainModels;
using StockService.Models.Dtos;
using StockService.Models.DTOs;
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
            try
            {
                var response = await _stockService.ListAvailableStockAsync();

                return Ok(response);
            }
            catch (Exception)
            {
                throw;
            }

        }

        // GET: api/Stock/selected
        [HttpPost("selected")]
        public async Task<ActionResult<StockDto>> GetByArticleNumbers([FromBody] ProductListDto dto)
        {
            try
            {
                var response = await _stockService.FindFromArticleNumberListAsync(dto);

                if (response.Stocks.Count() == 0)
                {
                    return NotFound("Stocks not found");
                }

                return Ok(response);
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

        // PATCH: api/Stock/{id}/increase
        [HttpPatch("{articleNumber}/increase")]
        public async Task<IActionResult> Increase(string articleNumber, [FromBody] ChangeStockDto dto)
        {
            try
            {
                var result = await _stockService.IncreaseStockAsync(articleNumber, dto);

                if (result == false)
                {
                    return NotFound("Article not found");
                }

                return NoContent();
            }
            catch (ArgumentException e)
            {
                return BadRequest(e.Message);
            }
            catch(FormatException e)
            {
                return BadRequest(e.Message);
            }
            catch (Exception)
            {
                throw; 
            }
        }

        // PATCH: api/Stock/{id}/decrease
        [HttpPatch("{articleNumber}/decrease")]
        public async Task<IActionResult> Decrease(string articleNumber, [FromBody] ChangeStockDto dto)
        {
            try
            {
                var result = await _stockService.DecreaseStockAsync(articleNumber, dto);

                if (result == false)
                {
                    return NotFound("Article not found");
                }

                return NoContent();
            }
            catch (ArgumentException e)
            {
                return BadRequest(e.Message);
            }
            catch (FormatException e)
            {
                return BadRequest(e.Message);
            }
            catch (Exception)
            {
                throw;
            }
        }

        // POST: api/Stock
        [HttpPost]
        public async Task<ActionResult> Create([FromBody] CreateStockDto dto)
        {
            try
            {
                // UNDONE: Fortsätt här.
                await _stockService.CreateStockAsync(dto);

                return NoContent();
            }
            catch (ArgumentException e)
            {
                return BadRequest(e.Message);
            }
            catch (FormatException e)
            {
                return BadRequest(e.Message);
            }
            catch (Exception)
            {
                throw;
            }
        }
        [Authorize(Policy = AppRoles.Customer)]
        [HttpPut("decrease")]
        public async Task<IActionResult> DecreaseStocksFromOrder([FromBody] StockListDto dto)
        {
            try
            {
                // TODO: Machine JWT
                await _stockService.DecreaseStockFromOrderAsync(dto);
                return NoContent();
            }
            catch (Exception ex)
            {
                // TODO: Bättre loggning.
                return StatusCode(StatusCodes.Status500InternalServerError, $"An unexpected error has occurred: {ex.Message}.");
            }
        }
    }
}
