using Application.Contracts.Accounts.Operations;
using Application.Contracts.Services;
using Microsoft.AspNetCore.Mvc;
using Presentation.Htp.Models;
using System.Diagnostics;

namespace Presentation.Htp.Controlers;

[ApiController]
[Route("api/account")]
public class AccountController : ControllerBase
{
    private readonly IAccountService _accountService;

    public AccountController(IAccountService accountService)
    {
        _accountService = accountService;
    }

    [HttpPost("balance")]
    public ActionResult<decimal> GetBalance([FromBody] SessionRequest httpRequest)
    {
        var request = new GetBalance.Request(httpRequest.SessionId);

        GetBalance.Response response = _accountService.GetBalance(request);

        return response switch
        {
            GetBalance.Response.Success success => Ok(success.Account.Balance),
            GetBalance.Response.Failure failure => BadRequest(failure.Reason),
            _ => throw new UnreachableException(),
        };
    }

    [HttpPost("withdraw")]
    public ActionResult Withdraw([FromBody] WithdrawRequest httpRequest)
    {
        var request = new WithDraw.Request(httpRequest.SessionId, httpRequest.Amount);

        WithDraw.Response response = _accountService.WithDraw(request);

        return response switch
        {
            WithDraw.Response.Success success => Ok(),
            WithDraw.Response.Failure failure => BadRequest(failure.Reason),
            _ => throw new UnreachableException(),
        };
    }

    [HttpPost("deposit")]
    public ActionResult<decimal> Deposit([FromBody] DepositRequest httpRequest)
    {
        var request = new Deposit.Request(httpRequest.SessionId, httpRequest.Amount);

        Deposit.Response response = _accountService.Deposit(request);

        return response switch
        {
            Deposit.Response.Success success => Ok(),
            Deposit.Response.Failure failure => BadRequest(failure.Reason),
            _ => throw new UnreachableException(),
        };
    }

    [HttpPost("history")]
    public IActionResult GetHistory(
        [FromBody] SessionRequest httpRequest)
    {
        var request = new GetHistory.Request(httpRequest.SessionId);
        GetHistory.Response response = _accountService.History(request);

        return response switch
        {
            GetHistory.Response.Success success => Ok(success.Transactions),
            GetHistory.Response.Failure failure => BadRequest(failure.Reason),
            _ => throw new UnreachableException(),
        };
    }
}