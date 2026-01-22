using Application.Abstractions;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Identity
{
	public class UserContext : IUserContext
	{
		private readonly IHttpContextAccessor _httpContextAccessor;

		public UserContext(IHttpContextAccessor httpContextAccessor)
		{
			_httpContextAccessor = httpContextAccessor;
		}

		public Guid UserId {
			get {
				var user = _httpContextAccessor.HttpContext?.User;

				var userId = user?.FindFirstValue(ClaimTypes.NameIdentifier);

				if (!Guid.TryParse(userId, out Guid id))
					throw new UnauthorizedAccessException();
				
				return id;
			}		
		}
	}
}
