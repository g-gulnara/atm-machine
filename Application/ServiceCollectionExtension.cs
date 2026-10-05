using Application.Abstractions.Persistence.Repository;
using Application.Authorization;
using Application.Contracts.Services;
using Application.Service;
using Domain.Accounts.ValueObjects;
using Microsoft.Extensions.DependencyInjection;

namespace Application;

public static class ServiceCollectionExtension
{
    public static IServiceCollection AddApplication(this IServiceCollection services, PinCode systemPassword)
    {
        services.AddScoped<IAccountService, AccountService>();
        services.AddScoped<ISessionService>(
            sp => new SessionService(
                sp.GetRequiredService<IAccountRepository>(),
                sp.GetRequiredService<ISessionRepository>(),
                systemPassword));

        services.AddScoped<SessionAuthorizer>();
        return services;
    }
}