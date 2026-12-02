public struct CurrencyAmount
{
    private decimal amount;
    private string currency;

    public CurrencyAmount(decimal amount, string currency)
    {
        this.amount = amount;
        this.currency = currency;
    }

    public static bool operator ==(CurrencyAmount left, CurrencyAmount right)
    {
        if (left.currency != right.currency)
        {
            throw new ArgumentException("Currencies must match.");

        }

        return left.amount == right.amount;
    }

    public static bool operator != (CurrencyAmount left, CurrencyAmount right)
    {
        return !(left == right);
    }

    // TODO: implement comparison operators
    public static bool operator < (CurrencyAmount left, CurrencyAmount right)
    {
        if (left.currency != right.currency)
        {
            throw new ArgumentException("Currencies must match.");

        }

        return left.amount < right.amount;
    }

    public static bool operator > (CurrencyAmount left, CurrencyAmount right)
    {
        if (left.currency != right.currency)
        {
            throw new ArgumentException("Currencies must match.");

        }
        
        return left.amount > right.amount;
    }

    public static CurrencyAmount operator +(CurrencyAmount left, CurrencyAmount right)
    {
        if (left.currency != right.currency)
        {
            throw new ArgumentException("Currencies must match.");

        }
        
        return new CurrencyAmount(left.amount + right.amount, left.currency);
    }

    public static CurrencyAmount operator -(CurrencyAmount left, CurrencyAmount right)
    {
        if (left.currency != right.currency)
        {
            throw new ArgumentException("Currencies must match.");

        }
        
        return new CurrencyAmount(left.amount - right.amount, left.currency);
    }

    public static CurrencyAmount operator *(CurrencyAmount value, decimal factor)
    {
        
        return new CurrencyAmount(value.amount * factor, value.currency);
    }

    public static CurrencyAmount operator *(decimal factor, CurrencyAmount value)
    {
        
        return value * factor;
    }

    public static CurrencyAmount operator /(CurrencyAmount value, decimal divisor)
    {   
        return new CurrencyAmount(value.amount / divisor, value.currency);
    }

    public static explicit operator double(CurrencyAmount currAmount)
    {   
        return (double)currAmount.amount;
    }

    public static implicit operator decimal(CurrencyAmount currAmount)
    {
        return currAmount.amount;
    }
}
