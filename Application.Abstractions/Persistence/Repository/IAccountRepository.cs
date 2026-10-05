using Application.Abstractions.Persistence.Queries;
using Domain.Accounts;

namespace Application.Abstractions.Persistence.Repository;

public interface IAccountRepository
{
    Account? GetAccount(AccountQuery query);

    void Save(Account account);
}