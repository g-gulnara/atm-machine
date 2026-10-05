using Application.Contracts.Services;
using Application.Contracts.Sessions.Operations;
using Microsoft.AspNetCore.Mvc;
using Presentation.Htp.Models;
using System.Diagnostics;

namespace Presentation.Htp.Controlers;

[ApiController]
[Route("")]
public class SessionController : ControllerBase
{
    private readonly ISessionService _sessionService;

    public SessionController(ISessionService sessionService)
    {
        _sessionService = sessionService;
    }

    [HttpPost("user")]
    public IActionResult CreateUserSession([FromBody] CreateUserSessionRequest httpRequest)
    {
        var request = new CreateUserSession.Request(httpRequest.AccountId, httpRequest.Password);

        CreateUserSession.Response response = _sessionService.CreateUser(request);

        return response switch
        {
            CreateUserSession.Response.Success success => Ok(success),
            CreateUserSession.Response.Failure failure => Ok(failure),
            _ => throw new UnreachableException(),
        };
    }

    [HttpPost("admin")]
    public IActionResult CreateAdminSession([FromBody] CreateAdminSessionRequest httpRequest)
    {
        var request = new CreateAdminSession.Request(httpRequest.SystemPassword);

        CreateAdminSession.Response response = _sessionService.CreateAdmin(request);

        return response switch
        {
            CreateAdminSession.Response.Success success => Ok(success),
            CreateAdminSession.Response.Failure failure => Ok(failure),
            _ => throw new UnreachableException(),
        };
    }
}