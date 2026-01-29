using Application.Abstractions;
using Application.Abstractions.Repositories;
using Application.Abstractions.Services;
using Application.DTOs;
using AutoMapper;
using Domain.Entity;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Services
{
	public class AuthService : IAuthService
	{
		private readonly IPasswordHelper _passwordHash;
		private readonly ITokenGenerator _tokenGenerator;
		private readonly IAuthRepository _authRepository;
		private readonly IMapper _mapper;
		private readonly ILogger<AuthService> _logger;

		public AuthService(IPasswordHelper passwordHash, ITokenGenerator tokenGenerator, IAuthRepository authRepository, IMapper mapper, ILogger<AuthService> logger)
		{
			_passwordHash = passwordHash;
			_tokenGenerator = tokenGenerator;
			_authRepository = authRepository;
			_mapper = mapper;
			_logger = logger;
		}

		public async Task<LoginResponseDto> LoginUserAsync(LoginDto loginRequest)
		{
			_logger.LogInformation("Login attempt for user {UserName}", loginRequest.UserName);

			var user = await _authRepository.GetByUserNameAsync(loginRequest.UserName);

			if (user == null || !_passwordHash.VerifyPassword(loginRequest.Password, user.Password, user.Salt))
			{
				_logger.LogWarning("Failed login for {UserName}", loginRequest.UserName);
				throw new UnauthorizedAccessException("Invalid credentials");
			}

			var token = _tokenGenerator.GenerateToken(user);

			var response = _mapper.Map<LoginResponseDto>(user);
			response.JWTToken = token;

			return response;
		}

		public async Task<RegistrationResponseDto> RegistrationUserAsync(RegistrationDto registrationUser)
		{
			var existingUser = await _authRepository.GetByUserNameAsync(registrationUser.UserName);

			if (existingUser != null)
			{
				_logger.LogWarning("Registration attempt with existing username: {UserName}", registrationUser.UserName);
				throw new InvalidOperationException("Username already exists");
			}

			var user = _mapper.Map<User>(registrationUser);

			var (hash, salt) = _passwordHash.HashPassword(registrationUser.Password);

			user.Salt = salt;
			user.Password = hash;

			await _authRepository.AddAsync(user);

			_logger.LogInformation("User {UserName} registered successfully", user.UserName);
			return _mapper.Map<RegistrationResponseDto>(user);
		}
	}
}