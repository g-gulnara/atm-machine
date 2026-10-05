using Application.Abstractions.Persistence.Queries;
using Application.Abstractions.Persistence.Repository;
using Application.Contracts.Services;
using Application.Contracts.Sessions.Model;
using Application.Contracts.Sessions.Operations;
using Domain.Accounts;
using Domain.Accounts.ValueObjects;
using Domain.Sessions;

namespace Application.Service;

public sealed class SessionService : ISessionService
{
    private readonly IAccountRepository _accountRepository;

    private readonly ISessionRepository _sessionRepository;

    private readonly PinCode _systemPassWord;

    public SessionService(IAccountRepository accountRepository, ISessionRepository sessionRepository, PinCode passWord)
    {
        _accountRepository = accountRepository;
        _sessionRepository = sessionRepository;
        _systemPassWord = passWord;
    }

    public CreateUserSession.Response CreateUser(CreateUserSession.Request request)
    {
        Account? account = _accountRepository.GetAccount(AccountQuery.ById(request.AccountId));
        if (account == null)
        {
            return new CreateUserSession.Response.Failure("Account not found");
        }

        var passWord = new PinCode(request.PassWord);

        if (!account.Password.IsEqual(passWord))
        {
            return new CreateUserSession.Response.Failure("Wrong password");
        }

        var session = new UserSession(Guid.NewGuid(), account.AccountId);

        _sessionRepository.Save(session);

        return new CreateUserSession.Response.Success(
            new SessionDto(session.SessionId, "user"));
    }

    public CreateAdminSession.Response CreateAdmin(CreateAdminSession.Request request)
    {
        var passWord = new PinCode(request.PassWord);

        if (!passWord.IsEqual(_systemPassWord))
        {
            return new CreateAdminSession.Response.Failure("Wrong system password");
        }

        var session = new AdminSession(Guid.NewGuid());

        _sessionRepository.Save(session);

        return new CreateAdminSession.Response.Success(
            new SessionDto(session.SessionId, "admin"));
    }
}