namespace Application.Abstractions.Persistence.Queries;

public sealed class AccountQuery
{
    public long? AccountId { get; set; }

    private AccountQuery(long accountId)
    {
        AccountId = accountId;
    }

    public static AccountQuery ById(long accountId)
    {
        return new AccountQuery(accountId);
    }
}