namespace Domain.Accounts.ValueObjects;

public class PinCode
{
    public string Value { get; }

    public PinCode(string value)
    {
        if (string.IsNullOrEmpty(value) || value.Length < 4)
        {
            throw new ArgumentException("PassWord is invalid");
        }

        Value = value;
    }

    public bool IsEqual(PinCode pinCode)
    {
        return Value == pinCode.Value;
    }
}