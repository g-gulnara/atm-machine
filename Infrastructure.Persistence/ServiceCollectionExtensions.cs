using Application.Abstractions.Persistence;
using Application.Abstractions.Persistence.Repository;
using Domain.Accounts.ValueObjects;
using Infrustructure.Persistance.Repositories;
using Microsoft.Extensions.DependencyInjection;

namespace Infrustructure.Persistance;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddInfrastructurePersistence(this IServiceCollection services, PinCode systemPassword)
    {
        services.AddScoped<IPersistenceContext, PersistenceContext>();

        services.AddSingleton<IAccountRepository, AccountRepository>();
        services.AddSingleton<ISessionRepository, SessionRepository>();
        services.AddSingleton<ITransactionHistoryRepository, TransactionHistoryRepository>();

        return services;
    }
}