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

		public async Task<CategoryResponseDTO> CreateAsync(CategoryDTO dto, Guid userId)
		{
			var newCategory = new Category
			{
				CategoryName = dto.CategoryName,
				UserId = userId,
			};

			await _repository.CreateAsync(newCategory);

			if (newCategory == null)
				throw new InvalidOperationException("Category was not created");

			return new CategoryResponseDTO { CategoryId = newCategory.Id };
		}

		public async Task DeleteAsync(Guid id)
		{
			var category = await _repository.GetByIdAsync(id);

			if (category == null)
			{
				throw new InvalidOperationException($"Category with id: {id} does not exist");
			}

			await _repository.DeleteAsync(category);
		}
	}
}