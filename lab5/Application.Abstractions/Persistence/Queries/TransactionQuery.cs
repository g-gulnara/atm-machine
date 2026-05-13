namespace Application.Abstractions.Persistence.Queries;

public class TransactionQuery
{
    public long? AccountId { get; }

    private TransactionQuery(long accountId)
    {
        AccountId = accountId;
    }

    public static TransactionQuery ById(long accountId)
    {
        return new TransactionQuery(accountId);
    }
}