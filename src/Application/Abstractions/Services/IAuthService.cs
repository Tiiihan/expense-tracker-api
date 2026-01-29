using Application.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Abstractions.Services
{
	public interface IAuthService
	{
		Task<LoginResponseDto> LoginUserAsync(LoginDto loginRequest);
		Task<RegistrationResponseDto> RegistrationUserAsync(RegistrationDto registrationUser);
	}
}