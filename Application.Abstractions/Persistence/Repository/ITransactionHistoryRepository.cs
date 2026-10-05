using Application.Abstractions.Persistence.Queries;
using Domain.Accounts;

namespace Application.Abstractions.Persistence.Repository;

public interface ITransactionHistoryRepository
{
    void Add(TransactionRecord record);

    IReadOnlyList<TransactionRecord> GetTransaction(TransactionQuery query);
}