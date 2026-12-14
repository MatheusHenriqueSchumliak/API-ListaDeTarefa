using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace ListaDeTarefa.Exceptions
{
	public class ApiExceptionHandler(IProblemDetailsService problemDetailsService) : IExceptionHandler
	{
		public async ValueTask<bool> TryHandleAsync(HttpContext context, Exception exception, CancellationToken cancellationToken)
		{
			var status = exception switch
			{
				KeyNotFoundException => StatusCodes.Status404NotFound,
				ArgumentException => StatusCodes.Status400BadRequest,
				InvalidOperationException => StatusCodes.Status409Conflict,
				_ => 0
			};

			if (status == 0)
				return false;

			context.Response.StatusCode = status;
			var problem = new ProblemDetails { Status = status, Detail = exception.Message };
			var written = await problemDetailsService.TryWriteAsync(new ProblemDetailsContext
			{
				HttpContext = context,
				Exception = exception,
				ProblemDetails = problem
			});
			if (!written)
				await context.Response.WriteAsJsonAsync(problem, options: null, contentType: "application/problem+json", cancellationToken: cancellationToken);
			return true;
		}
	}
}
