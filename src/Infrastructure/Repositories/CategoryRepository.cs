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
	public class CategoryRepository : GenericRepository<Category>, ICategoryRepository
	{
		public CategoryRepository(ExpenseDbContext context) : base(context) { }

		public async Task<Category?> GetByIdAsync(Guid id, Guid userId)
		{
			return await _context.Categories.AsNoTracking().FirstOrDefaultAsync(c => c.Id == id && c.UserId == userId);
		}

		public async Task<Category?> GetByNameAsync(string categoryName, Guid userId)
		{
			return await _context.Categories.AsNoTracking().FirstOrDefaultAsync(c => c.UserId == userId && c.CategoryName == categoryName);
		}

		public async Task<IEnumerable<Category>> GetAllAsync(Guid userId) {
			return await _context.Categories.AsNoTracking().Where(c => c.UserId == userId).ToListAsync();
		}

		public async Task<bool> HasExpensesAsync(Guid categoryId, Guid userId)
		{
			return await _context.Expenses.AnyAsync(c => c.CategoryId == categoryId && c.UserId == userId);
		}
	}
}
