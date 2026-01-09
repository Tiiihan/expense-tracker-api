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

		public async Task<User> RegistrationUserAsync(User user)
		{
			var userByName = _contextDb.Users.FirstOrDefault(u => u.UserName == user.UserName);
			var userByPassword = _contextDb.Users.FirstOrDefault(u => u.Password == user.Password);

			if (userByName is not null || userByPassword is not null)
			{
				throw new ArgumentException($"User with password or username {user.UserName} already exists.");
			}

			_contextDb.Users.Add(user);
			await _contextDb.SaveChangesAsync();

			return user;
		}
	}
}
