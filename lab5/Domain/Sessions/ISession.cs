namespace Domain.Sessions;

public interface ISession
{
    Guid SessionId { get; }
}