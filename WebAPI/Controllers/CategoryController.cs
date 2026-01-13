using Application.Abstractions.Services;
using Application.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace WebAPI.Controllers
{
	[Route("api/[controller]")]
	[ApiController]
	public class CategoryController : ControllerBase
	{
		private readonly ICategoryService _categoryService;

		public CategoryController(ICategoryService categoryService)
		{
			_categoryService = categoryService;
		}

		[HttpPost("create")]
		[Authorize]
		public async Task<IActionResult> CreateCategory([FromBody] CategoryDTO dto)
		{
			var id = HttpContext.User.FindFirstValue("userId");

			if (Guid.TryParse(id, out Guid userId))
			{
				return Ok(await _categoryService.CreateAsync(dto, userId));
			}
			
			return Ok();
		}

		[HttpPost("delete_{id}")]
		[Authorize]
		public async Task<IActionResult> DeleteCategory(Guid id)
		{
			await _categoryService.DeleteAsync(id);
			
			return NoContent();
		}
	}
}
