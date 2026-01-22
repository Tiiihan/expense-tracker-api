using Microsoft.EntityFrameworkCore;
using WebAPI.Configuration.Extensions;
using static Microsoft.AspNetCore.Http.StatusCodes;

namespace WebAPI.Middleware
{
	public class ErrorHandlerMiddleware
	{
		private readonly RequestDelegate _next;

		public ErrorHandlerMiddleware(RequestDelegate next)
		{
			_next = next;
		}

		public async Task Invoke(HttpContext context)
		{
			try
			{
				await _next(context);
			}
			catch (UnauthorizedAccessException ex)
			{
				await context.Response
					.WithStatusCode(Status401Unauthorized)
					.WithJsonContent(ex.Message);
			}
			catch (ArgumentNullException ex)
			{
				await context.Response
					.WithStatusCode(Status404NotFound)
					.WithJsonContent(ex.Message);
			}
			catch (ArgumentException ex)
			{
				await context.Response
					.WithStatusCode(Status404NotFound)
					.WithJsonContent(ex.Message);
			}
			catch (DbUpdateException ex)
			{
				await context.Response
					.WithStatusCode(Status409Conflict)
					.WithJsonContent(ex.Message);
			}
			catch (InvalidOperationException ex)
			{
				await context.Response 
					.WithStatusCode(Status400BadRequest)
					.WithJsonContent(ex.Message);
			}
		}
	}
}