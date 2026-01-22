using Application.Abstractions;
using Application.Abstractions.Repositories;
using Application.Abstractions.Services;
using Domain.Entity;
using Infrastructure.Db;
using Infrastructure.Repositories;
using Infrastructure.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Tokens;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Configuration
{
	public static class DependencyInjection
	{
		public static IServiceCollection AddInfrustructure(this IServiceCollection services, IConfiguration configuration)
		{
			services.AddDbContext<ExpenseDbContext>(options =>
				options.UseSqlServer(configuration.GetConnectionString("DefaultConnection")));

			services.AddScoped<IPasswordHelper, PasswordHelper>();
			services.AddScoped<ITokenGenerator, TokenGenerator>();

			services.AddScoped<IAuthRepository, AuthRepository>();
			services.AddScoped<ICategoryRepository, CategoryRepository>();
			services.AddScoped<IExpenseRepository, ExpenseRepository>();

			services.AddScoped<IAuthService, AuthService>();
			services.AddScoped<ICategoryService, CategoryService>();
			services.AddScoped<IExpenseService, ExpenseService>();

			services.AddScoped<IUserContext, UserContext>();

			services.AddOptions<JwtConfigurationOptions>().BindConfiguration("JwtConfiguration");

			var key = configuration.GetValue<string>("JwtConfiguration:Key");
			var issuer = configuration.GetValue<string>("JwtConfiguration:Issuer");
			var audience = configuration.GetValue<string>("JwtConfiguration:Audience");

			services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
					.AddJwtBearer(options =>
					{
						options.TokenValidationParameters = new TokenValidationParameters
						{
							ValidateIssuer = true,
							ValidateAudience = true,
							ValidateLifetime = true,
							ValidateIssuerSigningKey = true,
							ClockSkew = TimeSpan.Zero,
							ValidIssuer = issuer,
							ValidAudience = audience,
							IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(key))
						};

						options.Events = new JwtBearerEvents
						{
							OnAuthenticationFailed = context =>
							{
								Console.WriteLine($"Authentication failed: {context.Exception.Message}");
								return Task.CompletedTask;
							},
							OnChallenge = context =>
							{
								Console.WriteLine($"Token validation failed: {context.AuthenticateFailure?.Message}");
								return Task.CompletedTask;
							}
						};
					});

			return services;
		}
	}
}
