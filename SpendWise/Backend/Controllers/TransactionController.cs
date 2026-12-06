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
    public class TransactionController : ControllerBase
    {
        private readonly ITransactionService _transactionService;

        public TransactionController(ITransactionService transactionService)
        {
            _transactionService = transactionService;
        }

        [HttpGet]
        public async Task<IActionResult> GetPaged([FromQuery] TransactionFilterRequestDTO request)
        {
            var userId = GetUserId();
            var result = await _transactionService.GetPagedAsync(userId, request);
            return Ok(result.Value);
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            var userId = GetUserId();
            var result = await _transactionService.GetByIdAsync(userId, id);
            if (result.IsFailure)
            {
                return NotFound(new { error = result.Error });
            }

            return Ok(result.Value);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateTransactionRequestDTO request)
        {
            var userId = GetUserId();
            var result = await _transactionService.CreateAsync(userId, request);
            if (result.IsFailure)
            {
                return BadRequest(new { error = result.Error });
            }

            return Ok(result.Value);
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, [FromBody] UpdateTransactionRequestDTO request)
        {
            if (id != request.Id)
            {
                return BadRequest(new { error = "Id mismatch." });
            }

            var userId = GetUserId();
            var result = await _transactionService.UpdateAsync(userId, request);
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
            var result = await _transactionService.DeleteAsync(userId, id);
            if (result.IsFailure)
            {
                return BadRequest(new { error = result.Error });
            }

            return Ok(new { message = "Transaction deleted successfully." });
        }

        private string GetUserId() => User.FindFirstValue(ClaimTypes.NameIdentifier) ?? string.Empty;
    }
}
