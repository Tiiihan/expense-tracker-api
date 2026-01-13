using Application.Abstractions.Services;
using Application.DTOs;
using Infrastructure.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace WebAPI.Controllers
{
	[Route("api/[controller]")]
	[ApiController]
	public class ExpenseController : ControllerBase
	{
		private readonly IExpenseService _expenseService;

		public ExpenseController(IExpenseService expenseService)
		{
			_expenseService = expenseService;
		}

		[HttpPost("add")]
		[Authorize]
		public async Task<IActionResult> CreateExpense([FromBody] ExpenseDTO dto)
		{
			var id = HttpContext.User.FindFirstValue("userId");

			if (Guid.TryParse(id, out Guid userId))
			{
				await _expenseService.CreateAsync(dto, userId);
				return Ok();
			}

			return Unauthorized();
		}

		[HttpGet("get_expense_by_userId")]
		[Authorize]
		public async Task<IActionResult> GetExpenseByUserId()
		{
			var id = HttpContext.User.FindFirstValue("userId");

			if (Guid.TryParse(id, out Guid userId))
			{
				return Ok(await _expenseService.GetAllAsync(userId));
			}

			return Unauthorized();
		}

		[HttpGet("get_expense_by_category")]
		[Authorize]
		public async Task<IActionResult> GetExpenseByCategory([FromBody] string categoryName)
		{
			return Ok(await _expenseService.GetByCategory(categoryName));
		}

		[HttpPut("update")]
		[Authorize]
		public async Task<IActionResult> Update([FromBody] ExpenseDTO expense)
		{
			return Ok(await _expenseService.UpdateAsync(expense));
		}

		[HttpDelete]
		[Authorize]
		public async Task<IActionResult> Delete([FromBody] ExpenseDTO expense)
		{
			await _expenseService.DeleteAsync(expense);
			return Ok();
		}
	}
}
