using Application.Abstractions.Persistence.Queries;
using Application.Abstractions.Persistence.Repository;
using Domain.Accounts;

namespace Infrustructure.Persistance.Repositories;

public sealed class AccountRepository : IAccountRepository
{
    private readonly Dictionary<long, Account> _accounts = new Dictionary<long, Account>();

    public Account? GetAccount(AccountQuery query)
    {
        if (query.AccountId == null)
        {
            return null;
        }

        _accounts.TryGetValue(query.AccountId.Value, out Account? account);
        return account;
    }

    public void Save(Account account)
    {
        _accounts[account.AccountId] = account;
    }
}