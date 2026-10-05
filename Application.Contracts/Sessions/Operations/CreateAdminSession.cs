using Application.Contracts.Sessions.Model;

namespace Application.Contracts.Sessions.Operations;

public static class CreateAdminSession
{
    public sealed record Request(string PassWord);

    public abstract record Response
    {
        public sealed record Success(SessionDto Session) : Response;

        public sealed record Failure(string Reason) : Response;
    }
}