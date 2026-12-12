using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace BookingWebAPi.Common
{
    public class ApiExceptionHandler : IExceptionHandler
    {
        private const int SqliteUniqueConstraintError = 2067;

        private readonly ILogger<ApiExceptionHandler> _logger;

        public ApiExceptionHandler(ILogger<ApiExceptionHandler> logger)
        {
            _logger = logger;
        }

        public async ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
        {
            int statusCode;
            string title;
            string detail = exception.Message;





            if (exception is NotFoundException)
            {
                statusCode = StatusCodes.Status404NotFound;
                title = "Not found";
            }

            else if (exception is ConflictException)
            {
                statusCode = StatusCodes.Status409Conflict;
                title = "Conflict";
            }

            else if (exception is BusinessRuleException)



            {
                statusCode = StatusCodes.Status422UnprocessableEntity;
                title = "Business rule violation";
            }

            else if (exception is DbUpdateException { InnerException: SqliteException { SqliteExtendedErrorCode: SqliteUniqueConstraintError } })
            {


                statusCode = StatusCodes.Status409Conflict;
                title = "Conflict";
                detail = "A record with the same unique value already exists.";
            }

            else
            {
                statusCode = StatusCodes.Status500InternalServerError;



                title = "Unexpected error";
                detail = "Something went wrong on the server.";
                _logger.LogError(exception, "Unexpected error");
            }

            if (statusCode != StatusCodes.Status500InternalServerError)

            {
                _logger.LogWarning("{Title}: {Detail}", title, detail);
            }

            var problem = new ProblemDetails
            {
                Status = statusCode,


                Title = title,
                Detail = detail


            };

            httpContext.Response.StatusCode = statusCode;
            await httpContext.Response.WriteAsJsonAsync(problem, cancellationToken);



            return true;
        }
    }
}