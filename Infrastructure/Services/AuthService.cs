using Application.Abstractions;
using Application.Abstractions.Repositories;
using Application.Abstractions.Services;
using Application.DTOs;
using Domain.Entity;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Services
{
	public class AuthService : IAuthService
	{
		private readonly IPasswordHelper _passwordHash;
		private readonly ITokenGenerator _tokenGenerator;
		private readonly IAuthRepository _authRepository;

		public AuthService(IPasswordHelper passwordHash, ITokenGenerator tokenGenerator, IAuthRepository authRepository)
		{
			_passwordHash = passwordHash;
			_tokenGenerator = tokenGenerator;
			_authRepository = authRepository;
		}

		public async Task<LoginResponseDTO> LoginUserAsync(LoginDTO loginRequest)
		{
			var user = await _authRepository.GetByUserNameAsync(loginRequest.UserName);

			if (user == null || !_passwordHash.VerifyPassword(loginRequest.Password, user.Password, user.Salt))
				throw new UnauthorizedAccessException("Invalid credentials");

			var token = _tokenGenerator.GenerateToken(user);

			return new LoginResponseDTO { UserId = user.Id, UserName = user.UserName, JWTToken = token };
		}

		public async Task<RegistrationResponseDTO> RegistrationUserAsync(RegistrationDTO registrationUser)
		{
			var (hash, salt) = _passwordHash.HashPassword(registrationUser.Password);

			var user = new User
			{
				UserName = registrationUser.UserName,
				Password = hash,
				Salt = salt
			};

			await _authRepository.RegistrationUserAsync(user);

			return new RegistrationResponseDTO { UserName = user.UserName, Id = user.Id };
		}
	}
}
