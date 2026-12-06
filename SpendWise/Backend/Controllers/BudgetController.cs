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
    public class BudgetController : ControllerBase
    {
        private readonly IBudgetService _budgetService;

        public BudgetController(IBudgetService budgetService)
        {
            _budgetService = budgetService;
        }

        [HttpGet]
        public async Task<IActionResult> GetPaged([FromQuery] BudgetFilterRequestDTO request)
        {
            var userId = GetUserId();
            var result = await _budgetService.GetPagedAsync(userId, request);
            return Ok(result.Value);
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            var userId = GetUserId();
            var result = await _budgetService.GetByIdAsync(userId, id);
            if (result.IsFailure)
            {
                return NotFound(new { error = result.Error });
            }

            return Ok(result.Value);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateBudgetRequestDTO request)
        {
            var userId = GetUserId();
            var result = await _budgetService.CreateAsync(userId, request);
            if (result.IsFailure)
            {
                return BadRequest(new { error = result.Error });
            }

            return Ok(result.Value);
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, [FromBody] UpdateBudgetRequestDTO request)
        {
            if (id != request.Id)
            {
                return BadRequest(new { error = "Id mismatch." });
            }

            var userId = GetUserId();
            var result = await _budgetService.UpdateAsync(userId, request);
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
            var result = await _budgetService.DeleteAsync(userId, id);
            if (result.IsFailure)
            {
                return BadRequest(new { error = result.Error });
            }

            return Ok(new { message = "Budget deleted successfully." });
        }

        private string GetUserId() => User.FindFirstValue(ClaimTypes.NameIdentifier) ?? string.Empty;
    }
}
