using Application.Contracts.Sessions.Operations;

namespace Application.Contracts.Services;

public interface ISessionService
{
    CreateUserSession.Response CreateUser(CreateUserSession.Request request);

    CreateAdminSession.Response CreateAdmin(CreateAdminSession.Request request);
}