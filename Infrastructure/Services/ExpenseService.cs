using Application.Abstractions.Repositories;
using Application.Abstractions.Services;
using Application.DTOs;
using Domain.Entity;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Services
{
	public class ExpenseService : IExpenseService
	{
		private readonly IExpenseRepository _expenseRepository;
		private readonly ICategoryRepository _categoryRepository;

		public ExpenseService(IExpenseRepository repository, ICategoryRepository categoryRepository)
		{
			_expenseRepository = repository;
			_categoryRepository = categoryRepository;
		}

		public async Task CreateAsync(ExpenseDTO dto, Guid userId)
		{
			var category = await _categoryRepository.GetByNameAsync(dto.CategoryName);

			if (category == null)
				throw new InvalidOperationException($"Category with name {dto.CategoryName} not exist");

			var expense = new Expense
			{
				Amount = dto.Amount,
				ExpenseDate = dto.ExpenseDate,
				CategoryId = category.Id,
				UserId = userId,
			};

			await _expenseRepository.AddAsync(expense);
		}

		public async Task<IEnumerable<ExpenseResponseDTO>> GetAllAsync(Guid userId)
		{
			var expenses = await _expenseRepository.GetAllByUserIdAsync(userId);

			return expenses.Select(e => new ExpenseResponseDTO
			{
				Amount = e.Amount,
				ExpenseDate = e.ExpenseDate,
				CategoryName = e.Category.CategoryName
			});
		}

		public async Task<IEnumerable<ExpenseResponseDTO>> GetByCategory(string categoryName)
		{
			var expenses = await _expenseRepository.GetByCategoryAsync(categoryName);

			return expenses.Select(e => new ExpenseResponseDTO
			{
				Amount = e.Amount,
				ExpenseDate = e.ExpenseDate,
				CategoryName = e.Category.CategoryName
			});
		}

		public async Task<IEnumerable<ExpenseResponseDTO>> GetOverTimeAsync(DateTime from, DateTime to)
		{
			if (from >= to)
				throw new InvalidOperationException("Date from can not be greater then date to");

			var expenses = await _expenseRepository.GetOverTimeAsync(from, to);

			return expenses.Select(e => new ExpenseResponseDTO 
			{
				Amount = e.Amount,
				ExpenseDate = e.ExpenseDate,
				CategoryName = e.Category.CategoryName
			});
		}

		public async Task<ExpenseResponseDTO> UpdateAsync(ExpenseDTO dto)
		{
			var categoryId = await _categoryRepository.GetByNameAsync(dto.CategoryName) 
				?? throw new InvalidOperationException("There is no such category");

			var expense = new Expense
			{
				Amount = dto.Amount,
				ExpenseDate = dto.ExpenseDate,
				CategoryId = categoryId.Id
			};

			await _expenseRepository.UpdateAsync(expense);

			return new ExpenseResponseDTO
			{
				Amount = expense.Amount,
				ExpenseDate = expense.ExpenseDate,
				CategoryName = expense.Category.CategoryName
			};
		}

		public async Task DeleteAsync(ExpenseDTO dto)
		{
			var category = await _categoryRepository.GetByNameAsync(dto.CategoryName)
				?? throw new InvalidOperationException("There is no such category");

			var expense = new Expense
			{
				Amount = dto.Amount,
				ExpenseDate = dto.ExpenseDate,
				CategoryId = category.Id
			};

			await _expenseRepository.RemoveAsync(expense);
		}
	}
}
