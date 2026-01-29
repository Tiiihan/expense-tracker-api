using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.DTOs
{
	public class RegistrationDto
	{
		[Required(ErrorMessage = "UserName is required.")]
		[MinLength(2, ErrorMessage = "UserName must be at least 2 characters.")]
		public string UserName { get; set; } = null!;

		[Required(ErrorMessage = "Password is required.")]
		[MinLength(8, ErrorMessage = "Password must be at least 8 characters.")]
		public string Password { get; set; } = null!;
	}
}
