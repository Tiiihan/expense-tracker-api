using Application.Abstractions.Repositories;
using Domain.Entity;
using Infrastructure.Db;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories
{
	internal class AuthRepository : IAuthRepository
	{
		private readonly ExpenseDbContext _contextDb;

		public AuthRepository(ExpenseDbContext context)
		{ 
			_contextDb = context;
		}

		public async Task<User> GetByUserNameAsync(string userName)
		{
			return await _contextDb.Users.AsNoTracking().FirstOrDefaultAsync(u => u.UserName == userName);
		}

		public async Task RegistrationUserAsync(User user)
		{
			_contextDb.Users.Add(user);
			await _contextDb.SaveChangesAsync();
		}
	}
}
