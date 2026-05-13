using Application.Abstractions.Persistence.Queries;
using Application.Abstractions.Persistence.Repository;
using Domain.Sessions;

namespace Infrustructure.Persistance.Repositories;

public sealed class SessionRepository : ISessionRepository
{
    private readonly Dictionary<Guid, ISession> _sessions = new Dictionary<Guid, ISession>();

    public ISession? GetSession(SessionQuery query)
    {
        return _sessions.GetValueOrDefault(query.SessionId);
    }

    public void Save(ISession session)
    {
        _sessions[session.SessionId] = session;
    }
}