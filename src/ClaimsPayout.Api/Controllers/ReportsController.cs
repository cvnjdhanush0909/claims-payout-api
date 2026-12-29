using ClaimsPayout.Api.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ClaimsPayout.Api.Controllers;

[ApiController]
[Route("api/reports")]
public class ReportsController(AppDbContext db) : ControllerBase
{
    [HttpGet("payouts")]
    public async Task<IActionResult> Payouts(DateOnly from, DateOnly to)
    {
        if (from == default || to == default || from > to)
            return Problem(statusCode: 400, title: "Give a valid from and to date.");

        var start = from.ToDateTime(TimeOnly.MinValue);
        var end = to.AddDays(1).ToDateTime(TimeOnly.MinValue);
        var rows = await db.Payouts
            .Where(p => p.PaidAtUtc >= start && p.PaidAtUtc < end)
            .GroupBy(p => p.PaidAtUtc.Date)
            .Select(g => new { Date = g.Key, Count = g.Count(), Total = g.Sum(p => p.Amount) })
            .OrderBy(x => x.Date)
            .ToListAsync();
        return Ok(rows);
    }
}