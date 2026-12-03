namespace Financial.Api.Enums;

public enum AccountType
{
    CheckingAccount = 1,
    SavingAccount = 2,
    DigitalWallet = 3,
    Cash = 4, 
    Investments = 5
}

public static class AccountTypeConverter
{
    public static bool TryFromInt(int value, out AccountType accountType)
    {
        if (Enum.IsDefined(typeof(AccountType), value))
        {
            accountType = (AccountType)value;
            return true;
        }
        
        accountType = default;
        return false;
    }

    public static AccountType FromInt(int value)
    {
        if (!Enum.IsDefined(typeof(AccountType), value))
        {
            throw new ArgumentOutOfRangeException(nameof(value), value, $"Valor inválido para {nameof(AccountType)}");
        }
        
        return (AccountType) value;
    }
}