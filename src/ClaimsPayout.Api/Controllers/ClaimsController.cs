using ClaimsPayout.Api.Contracts;
using ClaimsPayout.Api.Data;
using ClaimsPayout.Api.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ClaimsPayout.Api.Controllers;

[ApiController]
[Route("api/claims")]
public class ClaimsController(AppDbContext db) : ControllerBase
{
    [HttpPost]
    public async Task<ActionResult<ClaimResponse>> Create(CreateClaimRequest r)
    {
        var claim = new Claim { PolicyNumber = r.PolicyNumber, ClaimedAmount = r.ClaimedAmount };
        db.Claims.Add(claim);
        await db.SaveChangesAsync();
        return CreatedAtAction(nameof(Get), new { id = claim.Id }, ClaimResponse.From(claim));
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<ClaimResponse>> Get(int id)
    {
        var claim = await db.Claims.FindAsync(id);
        return claim is null ? NotFound() : ClaimResponse.From(claim);
    }

    [HttpPost("{id:int}/approve")]
    public async Task<ActionResult<ClaimResponse>> Approve(int id, ApproveClaimRequest r)
    {
        var claim = await db.Claims.FindAsync(id);
        if (claim is null) return NotFound();
        claim.Approve(r.ApprovedAmount);
        await db.SaveChangesAsync();
        return ClaimResponse.From(claim);
    }

    [HttpPost("{id:int}/payouts")]
    public async Task<ActionResult<ClaimResponse>> Pay(int id, CreatePayoutRequest r)
    {
        var claim = await db.Claims.FindAsync(id);
        if (claim is null) return NotFound();
        if (await db.Payouts.AnyAsync(p => p.Reference == r.Reference))
            return Problem(statusCode: 409, title: "Payment reference already used.");
        claim.AddPayout(r.Amount, r.Reference, DateTime.UtcNow);
        await db.SaveChangesAsync();
        return ClaimResponse.From(claim);
    }
}