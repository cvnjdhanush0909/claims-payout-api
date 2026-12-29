using ClaimsPayout.Api.Models;

namespace ClaimsPayout.Tests;

public class ClaimTests
{
    private static Claim Approved(decimal amount)
    {
        var claim = new Claim { PolicyNumber = "DEMO-001", ClaimedAmount = 1000 };
        claim.Approve(amount);
        return claim;
    }

    [Fact]
    public void Payout_over_approved_amount_is_rejected() =>
        Assert.Throws<RuleViolationException>(
            () => Approved(800).AddPayout(801, "REF-001", DateTime.UtcNow));

    [Fact]
    public void Full_payment_marks_claim_paid()
    {
        var claim = Approved(800);
        claim.AddPayout(300, "REF-001", DateTime.UtcNow);
        claim.AddPayout(500, "REF-002", DateTime.UtcNow);
        Assert.Equal(ClaimStatus.Paid, claim.Status);
    }
}