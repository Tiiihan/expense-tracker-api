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

			if(user == null || !_passwordHash.VerifyPassword(loginRequest.Password, user.Password, user.Salt))
				throw new UnauthorizedAccessException("Invalid credentials");

			var token = _tokenGenerator.GenerateToken(user);

			return new LoginResponseDTO { UserId = user.Id, UserName = user.UserName, JWTToken = token };
		}

		public async Task<RegistrationResponseDTO> RegistrationUserAsync(RegistrationDTO registrationUser)
		{
			if (registrationUser == null)
			{
				throw new ArgumentNullException("DTO can not be null");
			}

			var hashAndSalt = _passwordHash.HashPassword(registrationUser.Password);

			var newUser = new User
			{
				UserName = registrationUser.UserName,
				Password = hashAndSalt.hash,
				Salt = hashAndSalt.salt
			};

			var registratedUser = await _authRepository.RegistrationUserAsync(newUser);

			return new RegistrationResponseDTO { UserName = registratedUser.UserName, Id = registratedUser.Id };
		}
	}
}
