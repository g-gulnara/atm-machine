using Application.Contracts.Accounts.Models;

namespace Application.Contracts.Accounts.Operations;

public class GetHistory
{
    public sealed record Request(Guid SessionId);

    public abstract record Response
    {
        public sealed record Success(IReadOnlyList<TransactionDto> Transactions) : Response;

        public sealed record Failure(string Reason) : Response;
    }
}