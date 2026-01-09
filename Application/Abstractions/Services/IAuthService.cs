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
		Task<LoginResponseDTO> LoginUserAsync(LoginDTO loginRequest);
		Task<RegistrationResponseDTO> RegistrationUserAsync(RegistrationDTO registrationUser);
	}
}
