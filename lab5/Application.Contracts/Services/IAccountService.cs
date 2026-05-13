using Application.Contracts.Accounts.Operations;

namespace Application.Contracts.Services;

public interface IAccountService
{
    GetBalance.Response GetBalance(GetBalance.Request request);

    WithDraw.Response WithDraw(WithDraw.Request request);

    Deposit.Response Deposit(Deposit.Request request);

    GetHistory.Response History(GetHistory.Request request);
}