using Application.Abstractions;
using Application.Abstractions.Repositories;
using Application.Abstractions.Services;
using Application.DTOs;
using AutoMapper;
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
		private readonly IMapper _mapper;

		public AuthService(IPasswordHelper passwordHash, ITokenGenerator tokenGenerator, IAuthRepository authRepository, IMapper mapper)
		{
			_passwordHash = passwordHash;
			_tokenGenerator = tokenGenerator;
			_authRepository = authRepository;
			_mapper = mapper;
		}

		public async Task<LoginResponseDto> LoginUserAsync(LoginDto loginRequest)
		{
			var user = await _authRepository.GetByUserNameAsync(loginRequest.UserName);

			if (user == null || !_passwordHash.VerifyPassword(loginRequest.Password, user.Password, user.Salt))
				throw new UnauthorizedAccessException("Invalid credentials");

			var token = _tokenGenerator.GenerateToken(user);

			var response = this._mapper.Map<LoginResponseDto>(user);
			response.JWTToken = token;

			return response;
		}

		public async Task<RegistrationResponseDto> RegistrationUserAsync(RegistrationDto registrationUser)
		{
			var user = this._mapper.Map<User>(registrationUser);

			var (hash, salt) = _passwordHash.HashPassword(registrationUser.Password);

			user.Salt = salt;
			user.Password = hash;

			await _authRepository.AddAsync(user);

			return this._mapper.Map<RegistrationResponseDto>(user);
		}
	}
}
