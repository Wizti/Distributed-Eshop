using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ProductService.Exceptions;
using ProductService.Models.DTOs;
using ProductService.Services;

namespace ProductService.Controllers
{
    [Route("api/categories")]
    [ApiController]
    public class CategoryController : ControllerBase
    {
        private readonly IProductAppService _productAppService;

        public CategoryController(IProductAppService productAppService)
        {
            _productAppService = productAppService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllCategories()
        {
            try
            {
                var categoriesDto = await _productAppService.GetAllCategoriesAsync();
                return Ok(categoriesDto);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, $"An unexpected error has occurred: {ex.Message}.");
            }
        }

        [HttpGet("{prefix}")]
        public async Task<IActionResult> GetCategoryByPrefix(string prefix)
        {
            try
            {
                var category = await _productAppService.GetCategoryByPrefix(prefix);
                return Ok(category);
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
        public async Task<IActionResult> CreateCategory([FromBody] CreateCategoryDto dto)
        {
            try
            {
                var categoryDto = await _productAppService.CreateCategoryAsync(dto);
                return CreatedAtAction(nameof(GetCategoryByPrefix), new { prefix = categoryDto.Prefix }, categoryDto);
            }
            catch (DuplicateCategoryException ex)
            {
                return Conflict(ex.Message);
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

        [HttpPut("{prefix}")]
        public async Task<IActionResult> UpdateCategory(string prefix, [FromBody] UpdateCategoryDto dto)
        {
            try
            {
                await _productAppService.UpdateCategoryAsync(prefix, dto);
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
