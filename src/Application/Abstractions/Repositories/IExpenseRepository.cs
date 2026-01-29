using Application.DTOs;
using Domain.Entity;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Abstractions.Repositories
{
	public interface IExpenseRepository : IGenericRepository<Expense>
	{
		Task<IEnumerable<Expense>> GetAllByUserIdAsync(Guid userId);
		Task<IEnumerable<Expense>> GetByCategoryAsync(string categoryName, Guid userId);
		Task<IEnumerable<CategoryStatDto>> GetOverTimeAsync(DateTime from, DateTime to, Guid userId);
		Task<Expense?> GetByIdAsync(Guid expenseId, Guid userId);
	}
}