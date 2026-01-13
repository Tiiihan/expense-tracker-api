using Domain.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Abstractions.Repositories
{
	public interface IAuthRepository : IGenericRepository<User>
	{
		Task<User?> GetByUserNameAsync(string userName);
	}
}