namespace Application.Contracts.Accounts.Operations;

public class WithDraw
{
    public sealed record Request(Guid SessionId, decimal Amount);

    public abstract record Response
    {
        public sealed record Success() : Response;

        public sealed record Failure(string Reason) : Response;
    }
}