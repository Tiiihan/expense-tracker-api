using Domain.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Abstractions
{
	public interface IPasswordHelper
	{
		(string hash, byte[] salt) HashPassword(string password);
		bool VerifyPassword(string password, string storedHash, byte[] storedSalt);
	}
}
