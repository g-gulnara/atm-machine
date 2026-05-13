using Application.Abstractions.Persistence;
using Application.Abstractions.Persistence.Queries;
using Application.Authorization;
using Application.Contracts.Accounts.Operations;
using Application.Contracts.Services;
using Application.Mapping;
using Domain.Accounts;
using Domain.Accounts.ResultType;
using Domain.Sessions;

namespace Application.Service;

public sealed class AccountService : IAccountService
{
    public IPersistenceContext Context { get; }

    private readonly SessionAuthorizer _sessionAuthorizer;

    public AccountService(IPersistenceContext context)
    {
        Context = context;
        _sessionAuthorizer = new SessionAuthorizer(context.Sessions);
    }

    public GetBalance.Response GetBalance(GetBalance.Request request)
    {
        UserSession? session = _sessionAuthorizer.AuthorizeUser(request.SessionId);

        if (session == null)
        {
            return new GetBalance.Response.Failure("Unauthorized");
        }

        Account? account = Context.Accounts.GetAccount(AccountQuery.ById(session.AccountId));

        if (account == null)
        {
            return new GetBalance.Response.Failure("Account not Found");
        }

        return new GetBalance.Response.Success(AccountMapper.MapToDto(account));
    }

    public WithDraw.Response WithDraw(WithDraw.Request request)
    {
        UserSession? session = _sessionAuthorizer.AuthorizeUser(request.SessionId);

        if (session == null)
        {
            return new WithDraw.Response.Failure("Unauthorized");
        }

        Account? account = Context.Accounts.GetAccount(AccountQuery.ById(session.AccountId));

        if (account == null)
        {
            return new WithDraw.Response.Failure("Account not Found");
        }

        TransactionResult result = account.Withdraw(request.Amount);

        if (result is TransactionResult.Failure failure)
        {
            return new WithDraw.Response.Failure(failure.Reason);
        }

        if (result is TransactionResult.Success success)
        {
            Context.Accounts.Save(account);
            Context.TransactionHistory.Add(success.Record);
        }

        return new WithDraw.Response.Success();
    }

    public Deposit.Response Deposit(Deposit.Request request)
    {
        UserSession? session = _sessionAuthorizer.AuthorizeUser(request.SessionId);

        if (session == null)
        {
            return new Deposit.Response.Failure("Unauthorized");
        }

        Account? account = Context.Accounts.GetAccount(AccountQuery.ById(session.AccountId));

        if (account == null)
        {
            return new Deposit.Response.Failure("Account not Found");
        }

        TransactionResult result = account.Deposit(request.Amount);

        if (result is TransactionResult.Failure failure)
        {
            return new Deposit.Response.Failure(failure.Reason);
        }

        if (result is TransactionResult.Success success)
        {
            Context.Accounts.Save(account);
            Context.TransactionHistory.Add(success.Record);
        }

        return new Deposit.Response.Success();
    }

    public GetHistory.Response History(GetHistory.Request request)
    {
        UserSession? session = _sessionAuthorizer.AuthorizeUser(request.SessionId);

        if (session == null)
        {
            return new GetHistory.Response.Failure("Unauthorized");
        }

        IReadOnlyList<TransactionRecord> records = Context.TransactionHistory.GetTransaction(TransactionQuery.ById(session.AccountId));

        return new GetHistory.Response.Success(records.Select(TransactionMapper.MapToDto).ToList());
    }
}