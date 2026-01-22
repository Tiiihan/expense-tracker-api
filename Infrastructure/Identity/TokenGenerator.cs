using Application.Abstractions;
using Domain.Entity;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Identity
{
	public class TokenGenerator : ITokenGenerator
	{
		private readonly IOptions<JwtConfigurationOptions> _jwtOptions;

		public TokenGenerator(IOptions<JwtConfigurationOptions> jwtOptions)
		{
			_jwtOptions = jwtOptions;
		}

		public string GenerateToken(User user)
		{
			var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_jwtOptions.Value.Key));
			var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
			var claim = new[] { new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()), new Claim(ClaimTypes.Name, user.UserName) };

			var token = new JwtSecurityToken(
				issuer: _jwtOptions.Value.Issuer,
				audience: _jwtOptions.Value.Audience,
				claims: claim,
				expires: DateTime.UtcNow.AddMinutes(20),
				signingCredentials: creds);

			return new JwtSecurityTokenHandler().WriteToken(token);
		}
	}
}
