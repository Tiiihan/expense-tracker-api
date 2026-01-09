using Domain.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Abstractions.Repositories
{
	public interface ICategoryRepository
	{
		Task CreateAsync(Category category);

		Task<Category> GetByIdAsync(Guid id);
		Task DeleteAsync(Category category);
	}
}
