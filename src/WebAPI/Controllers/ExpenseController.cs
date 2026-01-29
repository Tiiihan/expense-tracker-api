using Application.Abstractions;
using Application.Abstractions.Services;
using Application.DTOs;
using Domain.Entity;
using Infrastructure;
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
		private readonly IUserContext _userContext;

		public ExpenseController(IExpenseService expenseService, IUserContext userContext)
		{
			_expenseService = expenseService;
			_userContext = userContext;
		}

		[HttpPost]
		[Authorize]
		public async Task<IActionResult> CreateExpense([FromBody] CreateExpenseDto dto)
		{
			await _expenseService.CreateAsync(dto, _userContext.UserId);

			return Created();
		}

		[HttpGet]
		[Authorize]
		public async Task<IActionResult> GetExpenseByUserId()
		{
			return Ok(await _expenseService.GetAllAsync(_userContext.UserId));
		}

		[HttpGet("by-category/{categoryName}")]
		[Authorize]
		public async Task<IActionResult> GetExpenseByCategory(string categoryName)
		{
			return Ok(await _expenseService.GetByCategory(categoryName, _userContext.UserId));
		}

		[HttpGet("period")]
		[Authorize]
		public async Task<IActionResult> GetExpenseOverTime([FromQuery] DateTime startDate, [FromQuery] DateTime endDate)
		{
			return Ok(await _expenseService.GetOverTimeAsync(startDate, endDate, _userContext.UserId));
		}

		[HttpPut]
		[Authorize]
		public async Task<IActionResult> Update([FromBody] UpdateExpenseDto expense)
		{
			return Ok(await _expenseService.UpdateAsync(expense, _userContext.UserId));
		}

		[HttpDelete("{expenseId}")]
		[Authorize]
		public async Task<IActionResult> Delete(Guid expenseId)
		{
			await _expenseService.DeleteAsync(expenseId, _userContext.UserId);
			return NoContent();
		}
	}
}
