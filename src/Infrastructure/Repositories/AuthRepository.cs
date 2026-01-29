using Application.Abstractions.Repositories;
using Domain.Entity;
using Infrastructure.Db;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories
{
	public class AuthRepository : GenericRepository<User>, IAuthRepository
	{
		public AuthRepository(ExpenseDbContext _context) : base(_context) {}

		public async Task<User?> GetByUserNameAsync(string userName)
		{
			return await _context.Users.AsNoTracking().FirstOrDefaultAsync(u => u.UserName == userName);
		}
	}
}