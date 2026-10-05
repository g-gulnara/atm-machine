using Application.Contracts.Accounts.Models;
using Domain.Accounts;

namespace Application.Mapping;

public static class AccountMapper
{
    public static AccountDto MapToDto(Account account)
    {
        return new AccountDto(account.AccountId, account.Balance.Value);
    }
}