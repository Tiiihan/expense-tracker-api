using Domain.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Abstractions.Repositories
{
	public interface ICategoryRepository : IGenericRepository<Category>
	{
		Task<Category?> GetByIdAsync(Guid id, Guid userId);
		Task<Category?> GetByNameAsync(string categoryName, Guid userId);
		Task<IEnumerable<Category>> GetAllAsync(Guid userId);
		Task<bool> HasExpensesAsync(Guid categoryId, Guid userId);
	}
}