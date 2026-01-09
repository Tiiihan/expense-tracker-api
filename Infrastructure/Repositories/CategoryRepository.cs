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
	public class CategoryRepository : ICategoryRepository
	{
		private readonly ExpenseDbContext _context;

		public CategoryRepository(ExpenseDbContext context)
		{
			_context = context;
		}

		public async Task CreateAsync(Category category)
		{
			_context.Categories.Add(category);
			await _context.SaveChangesAsync();
		}

		public async Task<Category> GetByIdAsync(Guid id)
		{
			return await _context.Categories.AsNoTracking().FirstOrDefaultAsync(c => c.Id == id);
		}

		public async Task DeleteAsync(Category category)
		{
			_context.Categories.Remove(category);
			await _context.SaveChangesAsync();
		}
	}
}
