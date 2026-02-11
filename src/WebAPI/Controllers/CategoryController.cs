using Application.Abstractions;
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
		private readonly IUserContext _userContext;

		public CategoryController(ICategoryService categoryService, IUserContext userContext)
		{
			_categoryService = categoryService;
			_userContext = userContext;
		}

		[HttpGet]
		[Authorize]
		public async Task<IActionResult> GetAllCategoriesAsync() 
		{
			return Ok(await _categoryService.GetAllAsync(_userContext.UserId));
		}

		[HttpPost]
		[Authorize]
		public async Task<IActionResult> CreateCategory([FromBody] CategoryDto dto)
		{
			return Ok(await _categoryService.CreateAsync(dto, _userContext.UserId));
		}

		[HttpDelete("{categoryId}")]
		[Authorize]
		public async Task<IActionResult> DeleteCategory(Guid categoryId)
		{
			await _categoryService.DeleteAsync(categoryId, _userContext.UserId);

			return NoContent();
		}
	}
}
