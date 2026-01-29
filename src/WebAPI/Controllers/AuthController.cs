using Application.Abstractions.Services;
using Application.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace WebAPI.Controllers
{
	[Route("api/[controller]")]
	[ApiController]
	public class AuthController : ControllerBase
	{
		private readonly IAuthService _authService;

		public AuthController(IAuthService authService)
		{
			_authService = authService;
		}

		[HttpPost("registration")]
		public async Task<IActionResult> Registration([FromBody] RegistrationDto newUser)
		{
			if (!ModelState.IsValid)
				return BadRequest(ModelState);

			var registeredUser = await _authService.RegistrationUserAsync(newUser);

			return Ok(registeredUser);
		}

		[HttpPost("login")]
		public async Task<IActionResult> Login([FromBody] LoginDto user)
		{
			if(!ModelState.IsValid)
				return BadRequest(ModelState);

			var result = await _authService.LoginUserAsync(user);

			return Ok(result);
		}
	}
}
