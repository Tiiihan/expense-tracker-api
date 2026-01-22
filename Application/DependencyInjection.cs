using Application.Abstractions.Services;
using Infrastructure.Services;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace Application
{
	public static class DependencyInjection
	{
		public static IServiceCollection AddApplication(this IServiceCollection services)
		{
			services.AddAutoMapper(typeof(MappingProfile));

			services.AddScoped<IAuthService, AuthService>();
			services.AddScoped<ICategoryService, CategoryService>();
			services.AddScoped<IExpenseService, ExpenseService>();

			return services;
		}
	}
}
