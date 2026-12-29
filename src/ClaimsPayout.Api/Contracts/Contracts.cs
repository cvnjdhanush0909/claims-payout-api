using System.ComponentModel.DataAnnotations;
using ClaimsPayout.Api.Models;

namespace ClaimsPayout.Api.Contracts;

public record CreateClaimRequest(
    [Required, StringLength(30, MinimumLength = 5)] string PolicyNumber,
    [Range(0.01, 10_000_000)] decimal ClaimedAmount);

public record ApproveClaimRequest([Range(0.01, 10_000_000)] decimal ApprovedAmount);

public record CreatePayoutRequest(
    [Range(0.01, 10_000_000)] decimal Amount,
    [Required, StringLength(40, MinimumLength = 5)] string Reference);

public record ClaimResponse(int Id, string PolicyNumber, string Status,
    decimal ClaimedAmount, decimal ApprovedAmount, decimal PaidAmount)
{
    public static ClaimResponse From(Claim c) => new(c.Id, c.PolicyNumber,
        c.Status.ToString(), c.ClaimedAmount, c.ApprovedAmount, c.PaidAmount);
}