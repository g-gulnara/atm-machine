namespace Domain.Accounts;

public class TransactionRecord
{
    public Guid TransactionId { get; set; }

    public long AccountId { get; set; }

    public decimal Amount { get; set; }

    public string Type { get; set; }

    public TransactionRecord(long accountId, decimal amount, string type)
    {
        TransactionId = Guid.NewGuid();
        AccountId = accountId;
        Amount = amount;
        Type = type;
    }
}