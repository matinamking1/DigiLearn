using Blog.Api.Common.Exceptions;

namespace Blog.Api.Middleware
{
    public sealed class ExceptionHandlingMiddleware(
        RequestDelegate next,
        ILogger<ExceptionHandlingMiddleware> logger)
    {
        public async Task InvokeAsync(HttpContext context)
        {
            try
            {
                await next(context);
            }
            catch (Exception exception)
            {
                logger.LogError(
                    exception,
                    "An unhandled exception occurred.");

                if (context.Response.HasStarted)
                    throw;

                var statusCode = exception switch
                {
                    ApiException apiException =>
                        apiException.StatusCode,

                    _ => StatusCodes.Status500InternalServerError
                };

                context.Response.Clear();
                context.Response.StatusCode = statusCode;

                await context.Response.WriteAsJsonAsync(new
                {
                    StatusCode = statusCode,

                    Message = statusCode == 500
                        ? "An unexpected error occurred."
                        : exception.Message
                });
            }
        }
    }
}