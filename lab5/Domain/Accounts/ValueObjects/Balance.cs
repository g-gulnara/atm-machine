namespace Domain.Accounts.ValueObjects;

public class Balance
{
    public decimal Value { get; }

    public Balance(decimal value)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(value);

        Value = value;
    }

    public Balance Increase(decimal amount)
    {
        return new Balance(Value + amount);
    }

    public Balance Decrease(decimal amount)
    {
        return new Balance(Value - amount);
    }
}