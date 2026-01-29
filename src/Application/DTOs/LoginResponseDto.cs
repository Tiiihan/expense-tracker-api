using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.DTOs
{
	public class LoginResponseDto
	{
		public string UserName { get; set; } = null!;
		public string JWTToken { get; set; } = null!;
	}
}