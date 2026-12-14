using FluentValidation;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using OrderStock.Application.Common.Exceptions;
using OrderStock.Domain.Common;

namespace OrderStock.API.ExceptionHandling
{
    public class GlobalExceptionHandler:IExceptionHandler
    {
        private readonly ILogger<GlobalExceptionHandler> _logger;

        public GlobalExceptionHandler(ILogger<GlobalExceptionHandler> logger)
        {
            _logger = logger;
        }

        public async ValueTask<bool> TryHandleAsync(
            HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
        {
            var (status, title) = exception switch
            {
                ValidationException => (StatusCodes.Status400BadRequest, "Doğrulama hatası"),
                DomainException => (StatusCodes.Status400BadRequest, "İş kuralı ihlali"),
                NotFoundException => (StatusCodes.Status404NotFound, "Kayıt bulunamadı"),
                ConflictException => (StatusCodes.Status409Conflict, "Çakışma"),
                _ => (StatusCodes.Status500InternalServerError, "Beklenmeyen bir hata oluştu")
            };

            if (status == StatusCodes.Status500InternalServerError)
                _logger.LogError(exception, "Yakalanmamış hata");

            var problem = new ProblemDetails
            {
                Status = status,
                Title = title,
                Detail = status == StatusCodes.Status500InternalServerError ? null : exception.Message
            };

            if (exception is ValidationException validationException)
            {
                problem.Extensions["errors"] = validationException.Errors
                    .GroupBy(e => e.PropertyName)
                    .ToDictionary(g => g.Key, g => g.Select(e => e.ErrorMessage).ToArray());
            }

            httpContext.Response.StatusCode = status;
            await httpContext.Response.WriteAsJsonAsync(problem, cancellationToken);
            return true;
        }
    }
}
