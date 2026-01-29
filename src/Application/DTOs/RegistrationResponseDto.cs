using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.DTOs
{
	public class RegistrationResponseDto
	{
		public Guid Id { get; set; }
		public string UserName { get; set; } = null!;
	}
}
