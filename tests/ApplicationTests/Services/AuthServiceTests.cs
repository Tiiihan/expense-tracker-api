using Application.Abstractions;
using Application.Abstractions.Repositories;
using Application.DTOs;
using Application.Services;
using AutoMapper;
using Domain.Entity;
using FluentAssertions;
using Microsoft.Extensions.Logging;
using Moq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Xunit;

namespace ApplicationTests.Services
{
	public class AuthServiceTests
	{
		private readonly Mock<IPasswordHelper> _passwordHelperMock;
		private readonly Mock<ITokenGenerator> _tokenGeneratorMock;
		private readonly Mock<IAuthRepository> _authRepositoryMock;
		private readonly Mock<IMapper> _mapperMock;
		private readonly Mock<ILogger<AuthService>> _loggerMock;

		private readonly AuthService _authService;

		public AuthServiceTests()
		{
			_passwordHelperMock = new Mock<IPasswordHelper>();
			_tokenGeneratorMock = new Mock<ITokenGenerator>();
			_authRepositoryMock = new Mock<IAuthRepository>();
			_mapperMock = new Mock<IMapper>();
			_loggerMock = new Mock<ILogger<AuthService>>();

			_authService = new AuthService(
				_passwordHelperMock.Object,
				_tokenGeneratorMock.Object,
				_authRepositoryMock.Object,
				_mapperMock.Object,
				_loggerMock.Object);
		}

		[Fact]
		public async Task LoginUserAsync_ValidCredentials_ReturnsTokenAsync()
		{
			//Arrange
			var expectedLoggerMessage = "Login attempt for user";
			var realLoginDto = new LoginDto { UserName = "test_user", Password = "123456789" };

			var user = new User
			{
				Id = Guid.NewGuid(),
				UserName = realLoginDto.UserName,
				Password = "hashed_password",
				Salt = new byte[0]
			};

			var expectedToken = "valid_jwt_token";

			var loginResponseDto = new LoginResponseDto { UserName = user.UserName, JWTToken = expectedToken };

			_authRepositoryMock.Setup(x => x.GetByUserNameAsync(realLoginDto.UserName)).ReturnsAsync(user);

			_passwordHelperMock.Setup(x => x.VerifyPassword(realLoginDto.Password, user.Password, user.Salt)).Returns(true);

			_tokenGeneratorMock.Setup(x => x.GenerateToken(user)).Returns(expectedToken);

			_mapperMock.Setup(x => x.Map<LoginResponseDto>(user)).Returns(loginResponseDto);

			//Act
			var result = await _authService.LoginUserAsync(realLoginDto);

			//Assert
			Assert.NotNull(result);
			loginResponseDto.Should().BeEquivalentTo(result);

			_loggerMock.Verify(logger =>
						logger.Log(
							LogLevel.Information,
							It.IsAny<EventId>(),
							It.Is<It.IsAnyType>((v, _) =>
								v.ToString()!.Contains(expectedLoggerMessage)
							),
							It.IsAny<Exception>(),
							It.IsAny<Func<It.IsAnyType, Exception?, string>>()
						),
						Times.Once
					);
		}

		[Fact]
		public async Task LoginUserAsync_InvalidPassword_ThrowsUnauthorizedAccessExceptionAsync()
		{
			//Arrange
			var realLoginDto = new LoginDto { UserName = "test_user", Password = "wrong_password" };
			var expectedLoggerMessage = $"Failed login for {realLoginDto.UserName}";
			var expectedErrorMessage = "Invalid credentials";

			var user = new User
			{
				Id = Guid.NewGuid(),
				UserName = realLoginDto.UserName,
				Password = "hashed_password",
				Salt = new byte[0]
			};

			_authRepositoryMock.Setup(x => x.GetByUserNameAsync(realLoginDto.UserName)).ReturnsAsync(user);

			_passwordHelperMock.Setup(x => x.VerifyPassword(realLoginDto.Password, user.Password, user.Salt)).Returns(false);

			//Act & Assert
			try
			{
				await _authService.LoginUserAsync(realLoginDto);
			}
			catch (Exception ex)
			{
				ex.Should().BeOfType<UnauthorizedAccessException>();
				ex.Message.Should().Be(expectedErrorMessage);
			}

			_loggerMock.Verify(logger =>
			logger.Log(
				LogLevel.Warning,
				It.IsAny<EventId>(),
				It.Is<It.IsAnyType>((v, _) =>
					v.ToString()!.Contains(expectedLoggerMessage)),
				It.IsAny<Exception>(),
				It.IsAny<Func<It.IsAnyType, Exception?, string>>()),
				Times.Once);
		}

		[Fact]
		public async Task LoginUserAsync_UserNotFound_ThrowsUnauthorizedAccessExceptionAsync()
		{
			//Arrange
			var loginDto = new LoginDto { UserName = "user_notFound", Password = "password123" };
			var expectedErrorMessage = "Invalid credentials";
			var expectedLoggerMessage = $"Failed login for {loginDto.UserName}";

			_authRepositoryMock.Setup(x => x.GetByUserNameAsync(loginDto.UserName)).ReturnsAsync((User?)null);

			//Act & Assert
			try
			{
				await _authService.LoginUserAsync(loginDto);
			}
			catch (Exception ex)
			{
				ex.Should().BeOfType<UnauthorizedAccessException>();
				ex.Message.Should().Be(expectedErrorMessage);
			}

			_passwordHelperMock.Verify(x => x.VerifyPassword(
								It.IsAny<string>(),
								It.IsAny<string>(),
								It.IsAny<byte[]>()),
								Times.Never);

			_loggerMock.Verify(logger =>
			logger.Log(
				LogLevel.Warning,
				It.IsAny<EventId>(),
				It.Is<It.IsAnyType>((v, _) =>
					v.ToString()!.Contains(expectedLoggerMessage)),
				It.IsAny<Exception>(),
				It.IsAny<Func<It.IsAnyType, Exception?, string>>()),
				Times.Once);

		}

		[Fact]
		public async Task RegistrationUserAsync_ValidData_ReturnsRegistrationResponseDtoAsync()
		{
			// Arrange
			var regDto = new RegistrationDto { UserName = "new_user", Password = "password123" };
			var userEntity = new User { UserName = "new_user" };
			var responseDto = new RegistrationResponseDto { Id = Guid.NewGuid(), UserName = "new_user" };
			var expectedLoggerMessage = $"User {userEntity.UserName} registered successfully";

			var hashedPassword = "hashed_pass";
			var salt = new byte[] { 1, 2, 3 };

			_mapperMock.Setup(x => x.Map<User>(regDto)).Returns(userEntity);

			_passwordHelperMock.Setup(x => x.HashPassword(regDto.Password)).Returns((hashedPassword, salt));

			_mapperMock.Setup(x => x.Map<RegistrationResponseDto>(userEntity)).Returns(responseDto);

			// Act
			var result = await _authService.RegistrationUserAsync(regDto);

			// Assert
			result.Should().BeEquivalentTo(responseDto);

			userEntity.Password.Should().BeEquivalentTo(hashedPassword);
			userEntity.Salt.Should().BeEquivalentTo(salt);

			_authRepositoryMock.Verify(x => x.AddAsync(userEntity), Times.Once);

			_loggerMock.Verify(logger =>
						logger.Log(
							LogLevel.Information,
							It.IsAny<EventId>(),
							It.Is<It.IsAnyType>((v, _) =>
								v.ToString()!.Contains(expectedLoggerMessage)),
							It.IsAny<Exception>(),
							It.IsAny<Func<It.IsAnyType, Exception?, string>>()),
							Times.Once);
		}

		[Fact]
		public async Task RegistrationUserAsync_DuplicateUsername_ThrowsInvalidOperationExceptionAsync()
		{
			//Arrange
			var registrationDto = new RegistrationDto { UserName = "existing_userName", Password = "password" };
			var existingUser = new User { UserName = registrationDto.UserName };
			var expectedErrorMessage = "Username already exists";
			var expectedLoggerMessage = $"Registration attempt with existing username: {registrationDto.UserName}";

			_authRepositoryMock.Setup(x => x.GetByUserNameAsync(registrationDto.UserName)).ReturnsAsync(existingUser);

			//Act & Assert
			try
			{
				await _authService.RegistrationUserAsync(registrationDto);
			}
			catch (Exception ex)
			{
				ex.Should().BeOfType<InvalidOperationException>();
				ex.Message.Should().Be(expectedErrorMessage);
			}

			_passwordHelperMock.Verify(x => x.HashPassword(It.IsAny<string>()), Times.Never);

			_authRepositoryMock.Verify(x => x.AddAsync(It.IsAny<User>()), Times.Never);

			_loggerMock.Verify(logger =>
						logger.Log(
							LogLevel.Warning,
							It.IsAny<EventId>(),
							It.Is<It.IsAnyType>((v, _) =>
								v.ToString()!.Contains(expectedLoggerMessage)),
							It.IsAny<Exception>(),
							It.IsAny<Func<It.IsAnyType, Exception?, string>>()),
							Times.Once);
		}
	}
}