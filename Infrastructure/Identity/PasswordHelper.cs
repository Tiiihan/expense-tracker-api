using Application.Abstractions;
using Domain.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Identity
{
	public class PasswordHelper : IPasswordHelper
	{
		public (string hash, byte[] salt) HashPassword(string password)
		{
			byte[] salt = RandomNumberGenerator.GetBytes(16);

			var pbkdf2 = new Rfc2898DeriveBytes(
				password,
				salt,
				100_000,
				HashAlgorithmName.SHA256);

			byte[] hash = pbkdf2.GetBytes(32);

			return (Convert.ToBase64String(hash), salt);
		}

		public bool VerifyPassword(string password, string storedHash, byte[] storedSalt)
		{
			var pbkdf2 = new Rfc2898DeriveBytes(
				password,
				storedSalt,
				100_000,
				HashAlgorithmName.SHA256);

			byte[] computedHash = pbkdf2.GetBytes(32);

			return CryptographicOperations.FixedTimeEquals(Convert.FromBase64String(storedHash), computedHash);
		}
	}
}