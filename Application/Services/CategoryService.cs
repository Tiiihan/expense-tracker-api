using Application.Abstractions.Repositories;
using Application.Abstractions.Services;
using Application.DTOs;
using Domain.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Services
{
	public class CategoryService : ICategoryService
	{
		private readonly ICategoryRepository _repository;

		public CategoryService(ICategoryRepository categoryRepository)
		{ 
			_repository = categoryRepository;
		}

		public async Task<CategoryResponseDto> CreateAsync(CategoryDto dto, Guid userId)
		{
			var existing = await _repository.GetByNameAsync(dto.CategoryName, userId);

			if (existing != null)
				throw new InvalidOperationException("Category already exist");

			var newCategory = new Category
			{
				CategoryName = dto.CategoryName,
				UserId = userId,
			};

			await _repository.AddAsync(newCategory);

			return new CategoryResponseDto { CategoryId = newCategory.Id };
		}

		public async Task DeleteAsync(Guid categoryId, Guid userId)
		{
			var category = await _repository.GetByIdAsync(categoryId) ??
				throw new InvalidOperationException("There is no such category");

			if (category.UserId != userId)
				throw new UnauthorizedAccessException("You have no access");

			await _repository.RemoveAsync(category);
		}
	}
}