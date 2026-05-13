using Domain.Accounts.ResultType;
using Domain.Accounts.ValueObjects;

namespace Domain.Accounts;

public class Account
{
    public long AccountId { get; set; }

    public PinCode Password { get; set; }

    public Balance Balance { get; private set; }

    public Account(long accountId, PinCode password, Balance balance)
    {
        AccountId = accountId;
        Password = password;
        Balance = balance;
    }

    public TransactionResult Deposit(decimal amount)
    {
        if (amount <= 0)
        {
            return new TransactionResult.Failure("Amount must be greater than zero");
        }

        Balance = Balance.Increase(amount);
        return new TransactionResult.Success(new TransactionRecord(AccountId, amount, "deposit"));
    }

    public TransactionResult Withdraw(decimal amount)
    {
        if (amount <= 0)
        {
            return new TransactionResult.Failure("Amount must be greater than zero");
        }

        if (Balance.Value < amount)
        {
            return new TransactionResult.Failure("Account balance is lower");
        }

        Balance = Balance.Decrease(amount);
        return new TransactionResult.Success(new TransactionRecord(AccountId, amount, "withdraw"));
    }
}