using Application.Abstractions.Persistence.Queries;
using Application.Abstractions.Persistence.Repository;
using Domain.Accounts;

namespace Infrustructure.Persistance.Repositories;

public sealed class TransactionHistoryRepository : ITransactionHistoryRepository
{
    private readonly List<TransactionRecord> _records = new List<TransactionRecord>();

    public IReadOnlyList<TransactionRecord> GetTransaction(TransactionQuery query)
    {
        return _records
            .Where(r => r.AccountId == query.AccountId)
            .ToList();
    }

    public void Add(TransactionRecord record)
    {
        _records.Add(record);
    }
}