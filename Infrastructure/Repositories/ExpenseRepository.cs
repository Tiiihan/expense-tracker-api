using Application.Abstractions.Repositories;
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

		public async Task<IEnumerable<Expense>?> GetAllByUserIdAsync(Guid userId)
		{
			return await _context.Expenses.AsNoTracking().Include(c => c.Category).Where(e => e.UserId == userId).ToListAsync();
		}

		public async Task<IEnumerable<Expense>?> GetByCategoryAsync(string categoryName)
		{
			return await _context.Expenses.AsNoTracking().Where(e => e.Category.CategoryName == categoryName).ToListAsync();
		}

		public async Task<IEnumerable<Expense>?> GetOverTimeAsync(DateTime from, DateTime to)
		{
			return await _context.Expenses.AsNoTracking().Where(e => e.ExpenseDate >= from && e.ExpenseDate <= to).ToListAsync();
		}
	}
}