namespace Application.Abstractions.Persistence.Queries;

public class SessionQuery
{
    public Guid SessionId { get; }

    private SessionQuery(Guid sessionId)
    {
        SessionId = sessionId;
    }

    public static SessionQuery ById(Guid sessionId)
    {
        return new SessionQuery(sessionId);
    }
}