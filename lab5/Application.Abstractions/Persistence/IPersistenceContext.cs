using Application.Abstractions.Persistence.Repository;

namespace Application.Abstractions.Persistence;

public interface IPersistenceContext
{
    IAccountRepository Accounts { get; }

    ISessionRepository Sessions { get; }

    ITransactionHistoryRepository TransactionHistory { get; }
}