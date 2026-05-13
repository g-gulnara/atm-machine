using Application.Contracts.Accounts.Models;
using Domain.Accounts;

namespace Application.Mapping;

public class TransactionMapper
{
    public static TransactionDto MapToDto(TransactionRecord transaction)
    {
        return new TransactionDto(transaction.Type, transaction.Amount);
    }
}