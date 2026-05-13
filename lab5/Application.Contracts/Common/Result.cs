namespace Application.Contracts.Common;

public abstract record Result
{
    public sealed record Success : Result;

    public sealed record Failure(string Message) : Result;
}