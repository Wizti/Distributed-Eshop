using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ProductService.Data;
using ProductService.Exceptions;
using ProductService.Models.DTOs;
using ProductService.Services;
using SharedLib;

namespace ProductService.Controllers
{
    [Route("api/products")]
    [ApiController]
    public class ProductController : ControllerBase
    {
        private readonly IProductAppService _productAppService;

        public ProductController(IProductAppService productAppService)
        {
            _productAppService = productAppService;
        }

        [AllowAnonymous]
        [HttpGet]
        public async Task<IActionResult> GetProducts()
        {
            try
            {
                var productsDto = await _productAppService.GetAllProductsAsync();
                return Ok(productsDto);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, $"An unexpected error has occurred: {ex.Message}.");
            }
        }

        [AllowAnonymous]
        [HttpGet("{articleNumber}")]
        public async Task<IActionResult> GetProductByArticleNumber(string articleNumber)
        {
            try
            {
                var productDto = await _productAppService.GetProductByArticleNumberAsync(articleNumber);
                return Ok(productDto);
            }
            catch (NotFoundException ex)
            {
                return NotFound(ex.Message);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, $"An unexpected error has occurred: {ex.Message}.");
            }
        }

        [Authorize(Policy = AppRoles.Customer)]
        [HttpPost("pricesfororder")]
        public async Task<IActionResult> GetProductPricesForOrder([FromBody] ProductListDto dto)
        {
            try
            {
                var productPricesDto = await _productAppService.GetProductPricesForOrderAsync(dto);
                return Ok(productPricesDto);
            }
            catch (NotFoundException ex)
            {
                return NotFound(ex.Message);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, $"An unexpected error has occurred: {ex.Message}.");
            }
        }

        [HttpPost]
        public async Task<IActionResult> CreateProduct([FromBody] CreateProductDto dto)
        {
            try
            {
                var productDto = await _productAppService.CreateProductAsync(dto);
                return CreatedAtAction(nameof(GetProductByArticleNumber), new { articleNumber = productDto.ArticleNumber }, productDto);
            }
            catch (NotFoundException ex)
            {
                return NotFound(ex.Message);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
            catch (ExternalServiceUnavailableException ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, $"An unexpected error has occurred: {ex.Message}.");
            }
        }

        [HttpPut("{articleNumber}")]
        public async Task<IActionResult> UpdateProduct(string articleNumber, [FromBody] UpdateProductDto dto)
        {
            try
            {
                await _productAppService.UpdateProductAsync(articleNumber, dto);
                return NoContent();
            }
            catch (NotFoundException ex)
            {
                return NotFound(ex.Message);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, $"An unexpected error has occurred: {ex.Message}.");
            }
        }
    }
}
