using Microsoft.EntityFrameworkCore;
using WebAPI.Configuration.Extensions;
using static Microsoft.AspNetCore.Http.StatusCodes;

namespace WebAPI.Middleware
{
	public class ErrorHandlerMiddleware
	{
		private readonly RequestDelegate _next;
		private readonly ILogger<ErrorHandlerMiddleware> _logger;

		public ErrorHandlerMiddleware(RequestDelegate next, ILogger<ErrorHandlerMiddleware> logger)
		{
			_next = next;
			_logger = logger;
		}

		public async Task Invoke(HttpContext context)
		{
			try
			{
				await _next(context);
			}
			catch (UnauthorizedAccessException ex)
			{
				_logger.LogWarning(ex, "Unauthorized access attempt: {Message}", ex.Message);

				await context.Response
					.WithStatusCode(Status401Unauthorized)
					.WithJsonContent(ex.Message);
			}
			catch (ArgumentNullException ex)
			{
				_logger.LogInformation(ex, ex.Message);

				await context.Response
					.WithStatusCode(Status404NotFound)
					.WithJsonContent(ex.Message);
			}
			catch (ArgumentException ex)
			{
				_logger.LogWarning(ex, "Bad request: {Message}", ex.Message);

				await context.Response
					.WithStatusCode(Status400BadRequest)
					.WithJsonContent(ex.Message);
			}
			catch (DbUpdateException ex)
			{
				_logger.LogError(ex, "Database concurrency or constraint violation.");

				await context.Response
					.WithStatusCode(Status409Conflict)
					.WithJsonContent("Database conflict occured");
			}
			catch (InvalidOperationException ex)
			{
				_logger.LogWarning(ex, "Invalid operation: {Message}", ex.Message);

				await context.Response 
					.WithStatusCode(Status400BadRequest)
					.WithJsonContent(ex.Message);
			}
			catch (Exception ex)
			{
				_logger.LogError(ex, "Unhandled exception occurred!");
				await context.Response
					.WithStatusCode(Status500InternalServerError)
					.WithJsonContent("An unexpected error occurred. Please try again later.");
			}
		}
	}
}