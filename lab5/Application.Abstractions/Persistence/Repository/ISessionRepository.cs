using Application.Abstractions.Persistence.Queries;
using Domain.Sessions;

namespace Application.Abstractions.Persistence.Repository;

public interface ISessionRepository
{
    ISession? GetSession(SessionQuery query);

    void Save(ISession session);
}