using System;
using System.Collections.Generic;

public class Wallet
{
    private static int walletsCount = 0;
    public const int START_COINS = 0;

    private readonly Dictionary<CurrencyType, int> _balances = new Dictionary<CurrencyType, int>();
    private readonly Dictionary<CurrencyType, int> _maxBalances = new Dictionary<CurrencyType, int>();
    private bool _isBlocked;

    public int Balance => GetBalance(CurrencyType.Coins);
    public int PremiumBalance => GetBalance(CurrencyType.Premium);
    public bool IsBlocked => _isBlocked;
    public static int WalletsCount => walletsCount;

    public Wallet(int maxBalance)
        : this(START_COINS, maxBalance, false)
    {
    }

    public Wallet(int balance, int maxBalance, bool isBlocked = false)
    {
        if (balance < 0)
            throw new ArgumentOutOfRangeException(nameof(balance));
        if (maxBalance <= 0)
            throw new ArgumentOutOfRangeException(nameof(maxBalance));
        if (balance > maxBalance)
            throw new ArgumentOutOfRangeException(nameof(balance));

        _balances[CurrencyType.Coins] = balance;
        _maxBalances[CurrencyType.Coins] = maxBalance;

        _balances[CurrencyType.Premium] = 0;
        _maxBalances[CurrencyType.Premium] = int.MaxValue;

        _isBlocked = isBlocked;
        walletsCount++;
    }

    public int GetBalance(CurrencyType currency)
    {
        return _balances.TryGetValue(currency, out int value) ? value : 0;
    }

    public bool CanSpend(Price price)
    {
        return !_isBlocked && price.Amount <= GetBalance(price.Currency);
    }

    public void Spend(int amount)
    {
        if (amount <= 0)
            throw new ArgumentException("Sum must be > 0");

        Spend(new Price(amount, CurrencyType.Coins));
    }

    public void Spend(Price price)
    {
        if (price.Amount < 0)
            throw new ArgumentException("Sum must be >= 0");
        if (price.Amount == 0)
            return;
        if (_isBlocked)
            throw new InvalidOperationException("Wallet is blocked");
        if (price.Amount > GetBalance(price.Currency))
            throw new ArgumentException("You don't have enough money");

        _balances[price.Currency] = GetBalance(price.Currency) - price.Amount;
    }

    public void Spend(int amount, string reason)
    {
        Spend(amount);
        UnityEngine.Debug.Log($"reason: {reason}");
    }

    public void Add(int amount)
    {
        if (amount <= 0)
            throw new ArgumentException("Amount must be > 0", nameof(amount));

        Add(new Price(amount, CurrencyType.Coins));
    }

    public void Add(Price price)
    {
        if (price.Amount <= 0)
            throw new ArgumentException("Amount must be > 0", nameof(price));

        int current = GetBalance(price.Currency);
        int max = GetMax(price.Currency);

        if ((long)current + price.Amount > max)
            throw new ArgumentException("Too much");

        _balances[price.Currency] = current + price.Amount;
    }

    private int GetMax(CurrencyType currency)
    {
        return _maxBalances.TryGetValue(currency, out int value) ? value : int.MaxValue;
    }

    public void ChangeStatus(bool isBlocked) => _isBlocked = isBlocked;

    public override string ToString()
    {
        return $"coins: {GetBalance(CurrencyType.Coins)}/{GetMax(CurrencyType.Coins)}, " +
               $"premium: {GetBalance(CurrencyType.Premium)}, " +
               $"blocked: {_isBlocked}";
    }
}