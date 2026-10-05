using Application.Contracts.Accounts.Models;

namespace Application.Contracts.Accounts.Operations;

public static class GetBalance
{
    public sealed record Request(Guid SessionId);

    public abstract record Response
    {
        public sealed record Success(AccountDto Account) : Response;

        public sealed record Failure(string Reason) : Response;
    }
}