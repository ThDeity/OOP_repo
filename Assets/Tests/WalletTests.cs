using System;
using NUnit.Framework;

public class WalletTests
{
    // --- W1: монеты не уходят в минус ---
    [Test]
    public void Spend_MoreThanBalance_ThrowsAndBalanceUnchanged()
    {
        var wallet = new Wallet(100, 300);
        Assert.Throws<ArgumentException>(() => wallet.Spend(101));
        Assert.AreEqual(100, wallet.Balance);
    }

    [Test]
    public void Spend_ExactlyBalance_SucceedsAndBalanceIsZero()
    {
        var wallet = new Wallet(100, 300);
        wallet.Spend(100);
        Assert.AreEqual(0, wallet.Balance);
    }

    // --- W2: сумма операции > 0 ---
    [TestCase(0)]
    [TestCase(-1)]
    [TestCase(-50)]
    public void Add_NonPositiveAmount_Throws(int amount)
    {
        var wallet = new Wallet(100, 300);
        Assert.Throws<ArgumentException>(() => wallet.Add(amount));
        Assert.AreEqual(100, wallet.Balance);
    }

    [TestCase(0)]
    [TestCase(-50)]
    public void Add_PriceNonPositive_Throws(int amount)
    {
        var wallet = new Wallet(100, 300);
        Assert.Catch<ArgumentException>(() => wallet.Add(new Price(amount, CurrencyType.Coins)));
        Assert.AreEqual(100, wallet.Balance);
    }

    [Test]
    public void Add_IntZero_ThrowsWithAmountParam()
    {
        var wallet = new Wallet(100, 300);
        var ex = Assert.Throws<ArgumentException>(() => wallet.Add(0));
        Assert.AreEqual("amount", ex.ParamName);
    }

    [TestCase(0)]
    [TestCase(-1)]
    public void SpendInt_NonPositiveAmount_Throws(int amount)
    {
        var wallet = new Wallet(100, 300);
        Assert.Throws<ArgumentException>(() => wallet.Spend(amount));
    }

    [Test]
    public void Add_One_IsAllowedBoundary()
    {
        var wallet = new Wallet(100, 300);
        wallet.Add(1);
        Assert.AreEqual(101, wallet.Balance);
    }

    // --- W3: блокировка ---
    [Test]
    public void Spend_FromBlockedWallet_Throws()
    {
        var wallet = new Wallet(100, 300, true);
        Assert.Throws<InvalidOperationException>(() => wallet.Spend(10));
        Assert.AreEqual(100, wallet.Balance);
    }

    [Test]
    public void Add_ToBlockedWallet_IsAllowed()
    {
        var wallet = new Wallet(100, 300, true);
        wallet.Add(10);
        Assert.AreEqual(110, wallet.Balance);
    }

    [Test]
    public void CanSpend_Blocked_ReturnsFalse()
    {
        var wallet = new Wallet(100, 300, true);
        Assert.IsFalse(wallet.CanSpend(new Price(1, CurrencyType.Coins)));
    }

    // --- W4: лимит ---
    [Test]
    public void Add_AboveMaxBalance_Throws()
    {
        var wallet = new Wallet(95, 100);
        Assert.Throws<ArgumentException>(() => wallet.Add(6));
        Assert.AreEqual(95, wallet.Balance);
    }

    [Test]
    public void Add_ExactlyToMaxBalance_Succeeds()
    {
        var wallet = new Wallet(95, 100);
        wallet.Add(5);
        Assert.AreEqual(100, wallet.Balance);
    }

    // --- W5: конструктор ---
    [Test]
    public void Constructor_NegativeBalance_Throws() =>
        Assert.Throws<ArgumentOutOfRangeException>(() => new Wallet(-1, 100));

    [Test]
    public void Constructor_ZeroMax_Throws() =>
        Assert.Throws<ArgumentOutOfRangeException>(() => new Wallet(0, 0));

    [Test]
    public void Constructor_BalanceAboveMax_Throws() =>
        Assert.Throws<ArgumentOutOfRangeException>(() => new Wallet(101, 100));

    // --- W6: статика ---
    [Test]
    public void WalletsCount_IncrementsForEachNewWallet()
    {
        int before = Wallet.WalletsCount;
        _ = new Wallet(10, 100);
        _ = new Wallet(10, 100);
        Assert.AreEqual(before + 2, Wallet.WalletsCount);
    }

    // --- W7: константа ---
    [Test]
    public void StartCoins_IsZero() => Assert.AreEqual(0, Wallet.START_COINS);

    // --- W8: перегрузка ---
    [Test]
    public void SpendWithReason_DelegatesToFullSpend()
    {
        var wallet = new Wallet(100, 300);
        wallet.Spend(10, "test");
        Assert.AreEqual(90, wallet.Balance);
    }

    // --- премиум-валюта ---
    [Test]
    public void PremiumSpending_IsIndependentFromCoins()
    {
        var wallet = new Wallet(100, 300);
        wallet.Add(new Price(50, CurrencyType.Premium));
        wallet.Spend(new Price(30, CurrencyType.Premium));
        Assert.AreEqual(100, wallet.Balance);
        Assert.AreEqual(20, wallet.PremiumBalance);
    }
}