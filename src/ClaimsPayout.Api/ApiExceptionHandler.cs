using ClaimsPayout.Api.Models;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace ClaimsPayout.Api;

public class ApiExceptionHandler(ILogger<ApiExceptionHandler> logger) : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(HttpContext context, Exception ex, CancellationToken ct)
    {
        var (status, title) = ex switch
        {
            RuleViolationException => (422, ex.Message),
            DbUpdateConcurrencyException => (409, "The claim changed. Reload and retry."),
            DbUpdateException { InnerException: SqlException { Number: 2601 or 2627 } }
                => (409, "Payment reference already used."),
            _ => (500, "Unexpected error.")
        };
        if (status == 500) logger.LogError(ex, "Unhandled error");

        context.Response.StatusCode = status;
        await context.Response.WriteAsJsonAsync(
            new ProblemDetails { Status = status, Title = title }, ct);
        return true;
    }
}