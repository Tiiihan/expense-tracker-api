using Application.Abstractions.Services;
using Application.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace WebAPI.Controllers
{
	[Route("api/[controller]")]
	[ApiController]
	public class AuthController : Controller
	{
		private readonly IAuthService _authService;

		public AuthController(IAuthService authService)
		{
			_authService = authService;
		}

		[HttpPost("registration")]
		public async Task<IActionResult> Registration([FromBody] RegistrationDTO newUser)
		{
			if (!ModelState.IsValid)
				return BadRequest(ModelState);

			var registeredUser = await _authService.RegistrationUserAsync(newUser);

			if (registeredUser != null)
			{
				return Ok(registeredUser);
			}

			return BadRequest();
		}

		[HttpPost("login")]
		public async Task<IActionResult> Login([FromBody] LoginDTO user)
		{
			var result = await _authService.LoginUserAsync(user);

			return Ok(result);
		}
	}
}
