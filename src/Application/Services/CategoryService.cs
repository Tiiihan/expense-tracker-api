using Application.Abstractions.Repositories;
using Application.Abstractions.Services;
using Application.DTOs;
using AutoMapper;
using Domain.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Services
{
	public class CategoryService : ICategoryService
	{
		private readonly ICategoryRepository _repository;
		private readonly IMapper _mapper;

		public CategoryService(ICategoryRepository categoryRepository, IMapper mapper)
		{ 
			_repository = categoryRepository;
			_mapper = mapper;
		}

		public async Task<IEnumerable<CategoryResponseDto>> GetAllAsync(Guid userId) {
			var categories = await _repository.GetAllAsync(userId);

			return _mapper.Map<IEnumerable<CategoryResponseDto>>(categories);
		}

		public async Task<CategoryResponseDto> CreateAsync(CategoryDto dto, Guid userId)
		{
			var existing = await _repository.GetByNameAsync(dto.CategoryName, userId);

			if (existing != null)
				throw new InvalidOperationException("Category already exist");

			var newCategory = this._mapper.Map<Category>(dto);
			newCategory.UserId = userId;

			await _repository.AddAsync(newCategory);

			return this._mapper.Map<CategoryResponseDto>(newCategory);
		}

		public async Task DeleteAsync(Guid categoryId, Guid userId)
		{
			var category = await _repository.GetByIdAsync(categoryId, userId) ??
				throw new InvalidOperationException("There is no such category");

			var hasExpenses = await _repository.HasExpensesAsync(categoryId, userId);

			if (hasExpenses)
				throw new InvalidOperationException("You can not delete category, If it has expense.");

			await _repository.RemoveAsync(category);
		}
	}
}