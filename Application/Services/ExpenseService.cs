using Application.Abstractions.Repositories;
using Application.Abstractions.Services;
using Application.DTOs;
using AutoMapper;
using Domain.Entity;
using Microsoft.AspNetCore.Identity;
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
		private readonly IMapper _mapper;

		public ExpenseService(IExpenseRepository repository, ICategoryRepository categoryRepository, IMapper mapper)
		{
			_expenseRepository = repository;
			_categoryRepository = categoryRepository;
			_mapper = mapper;
		}

		public async Task CreateAsync(CreateExpenseDto dto, Guid userId)
		{
			var category = await _categoryRepository.GetByNameAsync(dto.CategoryName, userId);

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

		public async Task<IEnumerable<ExpenseResponseDto>> GetAllAsync(Guid userId)
		{
			var expenses = await _expenseRepository.GetAllByUserIdAsync(userId);

			return this._mapper.Map<IEnumerable<ExpenseResponseDto>>(expenses);
		}

		public async Task<IEnumerable<ExpenseResponseDto>> GetByCategory(string categoryName, Guid userId)
		{
			var expenses = await _expenseRepository.GetByCategoryAsync(categoryName, userId);

			return this._mapper.Map<IEnumerable<ExpenseResponseDto>>(expenses);
		}

		public async Task<IEnumerable<ExpenseAnalyticDto>> GetOverTimeAsync(DateTime from, DateTime to, Guid userId)
		{
			if (from > to)
				throw new InvalidOperationException("Date from can not be greater then date to");

			var endOfDay = to.Date.AddDays(1).AddTicks(-1);

			var expense = await _expenseRepository.GetOverTimeAsync(from, endOfDay, userId);

			var totalAmount = expense.Sum(e => e.Amount);

			return expense.GroupBy(e => e.CategoryId)
						  .Select(group =>
						  {
							  var groupTotal = group.Sum(e => e.Amount);

							  return new ExpenseAnalyticDto
							  {
								  CategoryName = group.First().Category.CategoryName,
								  TotalAmount = groupTotal,
								  Percentage = totalAmount == 0 ? 0 : (groupTotal / totalAmount) * 100
							  };
						  });
		}

		public async Task<ExpenseResponseDto> UpdateAsync(UpdateExpenseDto dto, Guid userId)
		{
			var expense = await _expenseRepository.GetByIdAsync(dto.Id, userId) ??
				throw new InvalidOperationException("There is no such expense");

			if (expense.UserId != userId)
				throw new UnauthorizedAccessException("You have no access to this expense");

			var category = await _categoryRepository.GetByNameAsync(dto.CategoryName, userId) ??
				throw new InvalidOperationException("There is no such category");

			expense.Amount = dto.Amount;
			expense.ExpenseDate = dto.ExpenseDate;
			expense.CategoryId = category.Id;
			expense.Category = category;

			await _expenseRepository.UpdateAsync(expense);

			return this._mapper.Map<ExpenseResponseDto>(expense);
		}

		public async Task DeleteAsync(Guid expenseId, Guid userId)
		{
			var expense = await _expenseRepository.GetByIdAsync(expenseId, userId) ??
				throw new InvalidOperationException("There is no such expense");

			await _expenseRepository.RemoveAsync(expense);
		}
	}
}
