namespace ClaimsPayout.Api.Models;

public enum ClaimStatus { Submitted, Approved, Paid }

public class RuleViolationException(string message) : Exception(message);

public class Payout
{
    public int Id { get; set; }
    public int ClaimId { get; set; }
    public required string Reference { get; set; }
    public decimal Amount { get; set; }
    public DateTime PaidAtUtc { get; set; }
}

public class Claim
{
    public int Id { get; set; }
    public required string PolicyNumber { get; set; }
    public decimal ClaimedAmount { get; set; }
    public decimal ApprovedAmount { get; private set; }
    public decimal PaidAmount { get; private set; }
    public ClaimStatus Status { get; private set; }
    public Guid Version { get; private set; } = Guid.NewGuid();
    public List<Payout> Payouts { get; } = [];

    public void Approve(decimal amount)
    {
        if (Status != ClaimStatus.Submitted)
            throw new RuleViolationException("Only a submitted claim can be approved.");
        CheckMoney(amount);
        if (amount > ClaimedAmount)
            throw new RuleViolationException("Approved amount cannot exceed the claimed amount.");

        ApprovedAmount = amount;
        Status = ClaimStatus.Approved;
        Version = Guid.NewGuid();
    }

    public Payout AddPayout(decimal amount, string reference, DateTime paidAtUtc)
    {
        if (Status != ClaimStatus.Approved)
            throw new RuleViolationException("Payouts are allowed only on approved claims.");
        CheckMoney(amount);
        if (PaidAmount + amount > ApprovedAmount)
            throw new RuleViolationException("Total payouts cannot exceed the approved amount.");

        var payout = new Payout { Amount = amount, Reference = reference, PaidAtUtc = paidAtUtc };
        Payouts.Add(payout);
        PaidAmount += amount;
        if (PaidAmount == ApprovedAmount) Status = ClaimStatus.Paid;
        Version = Guid.NewGuid();
        return payout;
    }

    private static void CheckMoney(decimal amount)
    {
        if (amount <= 0 || decimal.Round(amount, 2) != amount)
            throw new RuleViolationException("Amount must be positive with at most 2 decimal places.");
    }
}