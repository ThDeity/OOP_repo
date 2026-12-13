using System;
using NUnit.Framework;

public class ShopDoublesTests
{
    private static readonly DateTime SaleStart = new DateTime(2026, 6, 1, 0, 0, 0, DateTimeKind.Utc);
    private static readonly DateTime SaleEnd = new DateTime(2026, 6, 2, 0, 0, 0, DateTimeKind.Utc);

    private static Weapon MakeSword() =>
        new Weapon("Sword", 1, new Price(100, CurrencyType.Coins), Rarity.Common, 5);

    // --- Таймер распродажи через FakeTimeProvider ---
    [Test]
    public void SaleDiscount_AppliesInsideWindow()
    {
        var time = new FakeTimeProvider { UtcNow = SaleStart.AddHours(12) };
        var shop = new Shop(time: time, saleStart: SaleStart, saleEnd: SaleEnd, saleDiscountPercent: 20);
        var sword = MakeSword();
        shop.AddItem(sword);
        Assert.AreEqual(80, shop.GetFinalPrice(sword).Amount);
    }

    [Test]
    public void SaleDiscount_NotAppliedOutsideWindow()
    {
        var time = new FakeTimeProvider { UtcNow = SaleEnd.AddHours(1) };
        var shop = new Shop(time: time, saleStart: SaleStart, saleEnd: SaleEnd, saleDiscountPercent: 20);
        var sword = MakeSword();
        shop.AddItem(sword);
        Assert.AreEqual(100, shop.GetFinalPrice(sword).Amount);
    }

    // --- Случайная скидка дня через FakeRandomProvider ---
    [Test]
    public void DailyDiscount_WithFakeRandom_IsReproducible()
    {
        var random = new FakeRandomProvider(10, 25, 50);
        var shop = new Shop(random: random, dailyDiscountMin: 0, dailyDiscountMax: 100);
        var sword = MakeSword();
        shop.AddItem(sword);

        Assert.AreEqual(90, shop.GetFinalPrice(sword).Amount); // -10%
        Assert.AreEqual(75, shop.GetFinalPrice(sword).Amount); // -25%
        Assert.AreEqual(50, shop.GetFinalPrice(sword).Amount); // -50%
    }

    [Test]
    public void DailyDiscount_RepeatRun_IsDeterministic()
    {
        var shop1 = new Shop(random: new FakeRandomProvider(42), dailyDiscountMin: 0, dailyDiscountMax: 100);
        var shop2 = new Shop(random: new FakeRandomProvider(42), dailyDiscountMin: 0, dailyDiscountMax: 100);
        var sword = MakeSword();
        shop1.AddItem(sword);
        shop2.AddItem(sword);

        // Вызываем по одному разу
        int price1 = shop1.GetFinalPrice(sword).Amount;
        int price2 = shop2.GetFinalPrice(sword).Amount;

        Assert.AreEqual(price1, price2);
        Assert.AreEqual(58, price2); // 100 - 42 = 58
    }

    // --- Хранилище через FakeShopStorage ---
    [Test]
    public void Storage_AddItem_RecordsCall()
    {
        var storage = new FakeShopStorage();
        var shop = new Shop(storage: storage);
        shop.AddItem(MakeSword());
        Assert.AreEqual(1, storage.AddCalls);
        Assert.AreEqual(1, storage.Count);
    }

    [Test]
    public void Storage_GetItemByName_DelegatesToStorage()
    {
        var storage = new FakeShopStorage();
        var shop = new Shop(storage: storage);
        shop.GetItemByName("Sword");
        Assert.AreEqual(1, storage.FindCalls);
    }
}