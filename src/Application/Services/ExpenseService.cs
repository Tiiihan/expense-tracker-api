using Application.Abstractions.Repositories;
using Application.Abstractions.Services;
using Application.DTOs;
using AutoMapper;
using Domain.Entity;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Logging;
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
		private readonly ILogger<ExpenseService> _logger;

		public ExpenseService(IExpenseRepository repository, ICategoryRepository categoryRepository, IMapper mapper, ILogger<ExpenseService> logger)
		{
			_expenseRepository = repository;
			_categoryRepository = categoryRepository;
			_mapper = mapper;
			_logger = logger;
		}

		public async Task CreateAsync(CreateExpenseDto dto, Guid userId)
		{
			_logger.LogInformation("Creating expense for User {UserId}. Amount: {Amount}", userId, dto.Amount);

			var category = await _categoryRepository.GetByNameAsync(dto.CategoryName, userId);

			if (category == null)
			{
				_logger.LogWarning("CreateExpense failed. Category '{CategoryName}' not found for user {UserId}", dto.CategoryName, userId);
				throw new InvalidOperationException($"Category with name {dto.CategoryName} not exist");
			}

			var expense = new Expense
			{
				Amount = dto.Amount,
				ExpenseDate = dto.ExpenseDate,
				CategoryId = category.Id,
				UserId = userId,
			};

			await _expenseRepository.AddAsync(expense);
			_logger.LogInformation("Expense created successfully.");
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
			{
				_logger.LogWarning("Analytics failed. Date 'from' ({From}) is greater than 'to' ({To})", from, to);
				throw new InvalidOperationException("Date from can not be greater then date to");
			}

			var endOfDay = to.Date.AddDays(1).AddTicks(-1);

			var categoryStats = await _expenseRepository.GetOverTimeAsync(from, endOfDay, userId);

			var totalAmount = categoryStats.Sum(s => s.TotalAmount);

			return categoryStats.Select(s =>  new ExpenseAnalyticDto
							  {
								  CategoryName = s.CategoryName,
								  TotalAmount = s.TotalAmount,
								  Percentage = totalAmount == 0 ? 0 : (s.TotalAmount / totalAmount) * 100
							  });
		}

		public async Task<ExpenseResponseDto> UpdateAsync(UpdateExpenseDto dto, Guid userId)
		{
			var expense = await _expenseRepository.GetByIdAsync(dto.Id, userId);

			if (expense == null)
			{
				_logger.LogWarning("Update failed. Expense {ExpenseId} not found.", dto.Id);
				throw new InvalidOperationException("There is no such expense");
			}

			if (expense.UserId != userId)
			{
				_logger.LogWarning("Security Alert! User {UserId} tried to update expense {ExpenseId} belonging to another user.", userId, dto.Id);
				throw new UnauthorizedAccessException("You have no access to this expense");
			}

			var category = await _categoryRepository.GetByNameAsync(dto.CategoryName, userId) ??
				throw new InvalidOperationException("There is no such category");

			expense.Amount = dto.Amount;
			expense.ExpenseDate = dto.ExpenseDate;
			expense.CategoryId = category.Id;
			expense.Category = category;

			await _expenseRepository.UpdateAsync(expense);

			_logger.LogInformation("Expense {ExpenseId} updated successfully.", dto.Id);

			return _mapper.Map<ExpenseResponseDto>(expense);
		}

		public async Task DeleteAsync(Guid expenseId, Guid userId)
		{
			var expense = await _expenseRepository.GetByIdAsync(expenseId, userId);

			if (expense == null)
			{
				_logger.LogWarning("Delete failed. Expense {ExpenseId} not found.", expenseId);
				throw new InvalidOperationException("There is no such expense");
			}

			if (expense.UserId != userId)
				throw new UnauthorizedAccessException("You have no access");

			await _expenseRepository.RemoveAsync(expense);
			_logger.LogInformation("Expense {ExpenseId} deleted by User {UserId}", expenseId, userId);
		}
	}
}