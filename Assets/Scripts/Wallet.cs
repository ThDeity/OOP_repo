using System;

public class Wallet
{
    private static int walletsCount = 0;
    public const int START_COINS = 0;

    private int _balance, _maxBalance;
    private bool _isBlocked;

    public int Balance => _balance;
    public bool IsBlocked => _isBlocked;
    public static int WalletsCount => walletsCount;

    public Wallet(int maxBalance) { _balance = START_COINS; _maxBalance = maxBalance; _isBlocked = false; walletsCount++; }

    public Wallet(int balance, int maxBalance, bool isBlocked = false)
    {
        if (balance < 0)
            throw new ArgumentOutOfRangeException(nameof(balance));
        if (maxBalance <= 0)
            throw new ArgumentOutOfRangeException(nameof(maxBalance));

        _balance = balance;
        _maxBalance = maxBalance;
        _isBlocked = isBlocked;

        walletsCount += 1;
    }

    public void Spend(int amount)
    {
        if (amount > _balance)
            throw new ArgumentException("You don't have enough money");
        if (amount <= 0)
            throw new ArgumentException("Sum must be > 0");
        if (_isBlocked)
            throw new InvalidOperationException("Wallet is blocked");

        _balance -= amount;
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
        if (amount + _balance > _maxBalance)
            throw new ArgumentException("Too much");

        _balance += amount;
    }

    public void ChangeStatus(bool isBlocked) => _isBlocked = isBlocked;

    public override string ToString()
    {
        return $"current balance: {_balance}, max balance: {_maxBalance}." +
            $" Is wallet blocked? {_isBlocked}";
    }
}