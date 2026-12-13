using System;
using NUnit.Framework;

public class ShopItemTests
{
    // --- общие инварианты ShopItem ---
    [Test]
    public void ShopItem_BlankName_Throws()
    {
        Assert.Throws<ArgumentException>(() =>
            new Weapon("  ", 1, new Price(10, CurrencyType.Coins), Rarity.Common, 5));
    }

    [Test]
    public void ShopItem_NegativeAmount_Throws()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            new Weapon("Sword", -1, new Price(10, CurrencyType.Coins), Rarity.Common, 5));
    }

    [Test]
    public void ShopItem_ZeroAmount_Allowed()
    {
        var w = new Weapon("Sword", 0, new Price(10, CurrencyType.Coins), Rarity.Common, 5);
        Assert.AreEqual(0, w.Amount);
    }

    // --- Weapon ---
    [Test]
    public void Weapon_NegativeDamage_Throws()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            new Weapon("Sword", 1, new Price(10, CurrencyType.Coins), Rarity.Common, -1));
    }

    [Test]
    public void Weapon_ZeroDamage_Allowed()
    {
        var w = new Weapon("Sword", 1, new Price(10, CurrencyType.Coins), Rarity.Common, 0);
        Assert.AreEqual(0, w.Damage);
    }

    // --- Consumable ---
    [Test]
    public void Consumable_BlankEffect_Throws()
    {
        Assert.Throws<ArgumentException>(() =>
            new Consumable("Potion", 1, new Price(10, CurrencyType.Coins), Rarity.Common, " "));
    }

    // --- Upgrade ---
    [Test]
    public void Upgrade_BlankTarget_Throws()
    {
        Assert.Throws<ArgumentException>(() =>
            new Upgrade("Up", 1, new Price(10, CurrencyType.Coins), Rarity.Rare, ""));
    }

    // --- покупка на всех трёх типах (иерархия из ЛР2) ---
    private static ShopItem CreateWeapon() => new Weapon("Меч", 2, new Price(30, CurrencyType.Coins), Rarity.Common, 10);
    private static ShopItem CreateConsumable() => new Consumable("Зелье", 5, new Price(10, CurrencyType.Coins), Rarity.Common, "Heal");
    private static ShopItem CreateUpgrade() => new Upgrade("Щит", 1, new Price(50, CurrencyType.Coins), Rarity.Rare, "Shield");

    public static System.Collections.Generic.IEnumerable<TestCaseData> Items()
    {
        yield return new TestCaseData(new Func<ShopItem>(CreateWeapon)).SetName("Weapon");
        yield return new TestCaseData(new Func<ShopItem>(CreateConsumable)).SetName("Consumable");
        yield return new TestCaseData(new Func<ShopItem>(CreateUpgrade)).SetName("Upgrade");
    }

    [TestCaseSource(nameof(Items))]
    public void Purchase_DeductsMoneyAndStock(Func<ShopItem> factory)
    {
        var item = factory(); // Создаем чистый предмет
        var wallet = new Wallet(100, 300);
        int stockBefore = item.Amount;
        int moneyBefore = wallet.Balance;

        Assert.IsTrue(item.TryPurchase(wallet, item.BasePrice));
        Assert.AreEqual(stockBefore - 1, item.Amount);
        Assert.AreEqual(moneyBefore - item.BasePrice.Amount, wallet.Balance);
    }

    [TestCaseSource(nameof(Items))]
    public void Purchase_WithoutFunds_DoesNothing(Func<ShopItem> factory)
    {
        var item = factory();
        var wallet = new Wallet(0, 300);
        int stockBefore = item.Amount;

        Assert.IsFalse(item.TryPurchase(wallet, item.BasePrice));
        Assert.AreEqual(stockBefore, item.Amount);
    }

    [TestCaseSource(nameof(Items))]
    public void Purchase_EmptyStock_DoesNothing(Func<ShopItem> factory)
    {
        var item = factory();
        item.ChangeAmount(-item.Amount); // Обнуляем склад у чистого предмета
        var wallet = new Wallet(1000, 2000);

        Assert.IsFalse(item.TryPurchase(wallet, item.BasePrice));
    }
}