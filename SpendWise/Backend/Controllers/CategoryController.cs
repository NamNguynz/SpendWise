using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SpendWise.Backend.Models.DTOs;
using SpendWise.Backend.Services;

namespace SpendWise.Backend.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class CategoryController : ControllerBase
    {
        private readonly ICategoryService _categoryService;

        public CategoryController(ICategoryService categoryService)
        {
            _categoryService = categoryService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var userId = GetUserId();
            var result = await _categoryService.GetByUserAsync(userId);
            return Ok(result.Value);
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            var userId = GetUserId();
            var result = await _categoryService.GetByIdAsync(userId, id);
            if (result.IsFailure)
            {
                return NotFound(new { error = result.Error });
            }

            return Ok(result.Value);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateCategoryRequestDTO request)
        {
            var userId = GetUserId();
            var result = await _categoryService.CreateAsync(userId, request);
            if (result.IsFailure)
            {
                return BadRequest(new { error = result.Error });
            }

            return Ok(result.Value);
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, [FromBody] UpdateCategoryRequestDTO request)
        {
            if (id != request.Id)
            {
                return BadRequest(new { error = "Id mismatch." });
            }

            var userId = GetUserId();
            var result = await _categoryService.UpdateAsync(userId, request);
            if (result.IsFailure)
            {
                return BadRequest(new { error = result.Error });
            }

            return Ok(result.Value);
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            var userId = GetUserId();
            var result = await _categoryService.DeleteAsync(userId, id);
            if (result.IsFailure)
            {
                return BadRequest(new { error = result.Error });
            }

            return Ok(new { message = "Category deleted successfully." });
        }

        private string GetUserId() => User.FindFirstValue(ClaimTypes.NameIdentifier) ?? string.Empty;
    }
}
