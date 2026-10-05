namespace Infrustructure.Adapters;

public class InMemmorySessionRepository : ISessionPort
{
    private readonly Dictionary<Guid, Session> _sessions;
    
    public Session? Get(Guid sessionId)
    {
        return _sessions.GetValueOrDefault(sessionId);
    }
    
    public void Save(Session session)
    {
        _sessions[session.SessionId] = session;
    }
}