using Application.Abstractions.Repositories;
using Application.DTOs;
using Domain.Entity;
using Infrastructure.Db;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Repositories
{
	public class ExpenseRepository : GenericRepository<Expense>, IExpenseRepository
	{
		public ExpenseRepository(ExpenseDbContext context) : base(context) { }

		public async Task<IEnumerable<Expense>> GetAllByUserIdAsync(Guid userId)
		{
			return await _context.Expenses.AsNoTracking().Include(c => c.Category).Where(e => e.UserId == userId).ToListAsync();
		}

		public async Task<IEnumerable<Expense>> GetByCategoryAsync(string categoryName, Guid userId)
		{
			return await _context.Expenses.AsNoTracking().Include(c => c.Category).Where(e => e.UserId == userId && e.Category.CategoryName == categoryName).ToListAsync();
		}

		public async Task<IEnumerable<CategoryStatDto>> GetOverTimeAsync(DateTime from, DateTime to, Guid userId)
		{
			return await _context.Expenses.AsNoTracking()
										  .Where(e => e.UserId == userId && e.ExpenseDate >= from && e.ExpenseDate <= to)
										  .GroupBy(e => e.CategoryId)
										  .Select(group => new CategoryStatDto
										  { 
											  CategoryName = group.First().Category.CategoryName,
											  TotalAmount = group.Sum(e => e.Amount)
										  })
										  .ToListAsync();
		}

		public async Task<Expense?> GetByIdAsync(Guid expenseId, Guid userId)
		{
			return await _context.Expenses.AsNoTracking().Include(c => c.Category).FirstOrDefaultAsync(e => e.Id == expenseId && e.UserId == userId);
		}
	}
}