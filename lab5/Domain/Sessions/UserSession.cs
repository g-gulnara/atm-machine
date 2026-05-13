namespace Domain.Sessions;

public class UserSession : ISession
{
    public Guid SessionId { get; set; }

    public long AccountId { get; set; }

    public UserSession(Guid sessionId, long accountId)
    {
        AccountId = accountId;
        SessionId = sessionId;
    }
}