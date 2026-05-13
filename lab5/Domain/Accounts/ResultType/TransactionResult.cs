namespace Domain.Accounts.ResultType;

public abstract record TransactionResult
{
    public sealed record Success(TransactionRecord Record) : TransactionResult;

    public sealed record Failure(string Reason) : TransactionResult;
}