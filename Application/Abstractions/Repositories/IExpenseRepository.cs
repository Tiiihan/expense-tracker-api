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
		Task<IEnumerable<Expense>?> GetAllByUserIdAsync(Guid userId);
		Task<IEnumerable<Expense>?> GetByCategoryAsync(string categoryName);
		Task<IEnumerable<Expense>?> GetOverTimeAsync(DateTime from, DateTime to);
	}
}