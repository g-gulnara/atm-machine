using Application.Contracts.Sessions.Model;

namespace Application.Contracts.Sessions.Operations;

public static class CreateUserSession
{
    public sealed record Request(long AccountId, string PassWord);

    public abstract record Response
    {
        public sealed record Success(SessionDto Account) : Response;

        public sealed record Failure(string Reason) : Response;
    }
}