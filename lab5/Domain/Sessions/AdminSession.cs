namespace Domain.Sessions;

public class AdminSession : ISession
{
    public Guid SessionId { get; }

    public AdminSession(Guid sessionId)
    {
        SessionId = sessionId;
    }
}