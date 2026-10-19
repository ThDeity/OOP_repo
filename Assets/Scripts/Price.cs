using System;

public enum CurrencyType
{
    Coins,
    Premium
}

public enum Rarity
{
    Common,
    Rare,
    Epic
}

public readonly struct Price
{
    public int Amount { get; }
    public CurrencyType Currency { get; }

    public Price(int amount, CurrencyType currency)
    {
        if (amount < 0)
            throw new ArgumentOutOfRangeException(nameof(amount));

        Amount = amount;
        Currency = currency;
    }

    public Price WithAmount(int newAmount)
    {
        if (newAmount < 0)
            throw new ArgumentOutOfRangeException(nameof(newAmount));

        return new Price(newAmount, Currency);
    }

    public override string ToString() => $"{Amount} {Currency}";
}