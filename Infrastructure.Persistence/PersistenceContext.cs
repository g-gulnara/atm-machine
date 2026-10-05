using Application.Abstractions.Persistence;
using Application.Abstractions.Persistence.Repository;

namespace Infrustructure.Persistance;

public class PersistenceContext : IPersistenceContext
{
    public IAccountRepository Accounts { get; }

    public ISessionRepository Sessions { get; }

    public ITransactionHistoryRepository TransactionHistory { get; }

    public PersistenceContext(IAccountRepository accounts, ISessionRepository sessions, ITransactionHistoryRepository transactionHistory)
    {
        Accounts = accounts;
        Sessions = sessions;
        TransactionHistory = transactionHistory;
    }
}