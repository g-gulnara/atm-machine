using Application.Abstractions.Persistence.Queries;
using Application.Abstractions.Persistence.Repository;
using Domain.Sessions;

namespace Application.Authorization;

public class SessionAuthorizer
{
    private readonly ISessionRepository _session;

    public SessionAuthorizer(ISessionRepository session)
    {
        _session = session;
    }

    public UserSession? AuthorizeUser(Guid sessionId)
    {
        ISession? session = _session.GetSession(SessionQuery.ById(sessionId));
        return session as UserSession;
    }

    public AdminSession? AuthorizeAdmin(Guid sessionId)
    {
        ISession? session = _session.GetSession(SessionQuery.ById(sessionId));
        return session as AdminSession;
    }
}