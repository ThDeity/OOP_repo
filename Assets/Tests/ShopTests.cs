using System;
using NUnit.Framework;

public class ShopTests
{
    private static Shop MakeShop(params ShopItem[] items)
    {
        var shop = new Shop();
        foreach (var i in items) shop.AddItem(i);
        return shop;
    }

    [Test]
    public void AddItem_Null_Throws()
    {
        var shop = new Shop();
        Assert.Throws<ArgumentNullException>(() => shop.AddItem(null));
    }

    [Test]
    public void GetItemByName_Unknown_ReturnsNull()
    {
        Assert.IsNull(MakeShop().GetItemByName("Нет такого"));
    }

    [Test]
    public void GetItems_ReturnsCopy()
    {
        var shop = MakeShop(new Weapon("Sword", 1, new Price(10, CurrencyType.Coins), Rarity.Common, 5));
        var copy = shop.GetItems();
        copy[0] = null;
        Assert.IsNotNull(shop.GetItemByName("Sword"));
    }

    [Test]
    public void BuyItem_Unknown_ReturnsFalse()
    {
        var shop = MakeShop();
        Assert.IsFalse(shop.BuyItem("Арбалет", new Wallet(100, 300)));
    }

    [Test]
    public void BuyItem_InsufficientFunds_ReturnsFalse()
    {
        var potion = new Consumable("Зелье", 5, new Price(10, CurrencyType.Coins), Rarity.Common, "Heal");
        var shop = MakeShop(potion);
        var wallet = new Wallet(5, 300);
        Assert.IsFalse(shop.BuyItem("Зелье", wallet));
        Assert.AreEqual(5, potion.Amount);
        Assert.AreEqual(5, wallet.Balance);
    }

    [Test]
    public void BuyItem_BlockedWallet_ReturnsFalse()
    {
        var potion = new Consumable("Зелье", 5, new Price(10, CurrencyType.Coins), Rarity.Common, "Heal");
        var shop = MakeShop(potion);
        var wallet = new Wallet(100, 300, true);
        Assert.IsFalse(shop.BuyItem("Зелье", wallet));
        Assert.AreEqual(5, potion.Amount);
    }

    [Test]
    public void BuyItem_Available_Succeeds()
    {
        var potion = new Consumable("Зелье", 5, new Price(10, CurrencyType.Coins), Rarity.Common, "Heal");
        var shop = MakeShop(potion);
        var wallet = new Wallet(100, 300);
        Assert.IsTrue(shop.BuyItem("Зелье", wallet));
        Assert.AreEqual(4, potion.Amount);
        Assert.AreEqual(90, wallet.Balance);
    }

    [Test]
    public void GetFullPrice_SumsByCurrency()
    {
        var sword = new Weapon("Sword", 2, new Price(30, CurrencyType.Coins), Rarity.Common, 5);
        var premium = new Weapon("Premium", 1, new Price(100, CurrencyType.Premium), Rarity.Epic, 5);
        var shop = MakeShop(sword, premium);
        Assert.AreEqual(60, shop.GetFullPrice(CurrencyType.Coins));
        Assert.AreEqual(100, shop.GetFullPrice(CurrencyType.Premium));
    }

    [Test]
    public void WhatCanIBuy_OnlyAffordable()
    {
        var cheap = new Consumable("Cheap", 5, new Price(10, CurrencyType.Coins), Rarity.Common, "Heal");
        var expensive = new Weapon("Expensive", 1, new Price(1000, CurrencyType.Coins), Rarity.Epic, 50);
        var shop = MakeShop(cheap, expensive);
        var affordable = shop.WhatCanIBuy(new Wallet(50, 300));
        Assert.AreEqual(1, affordable.Count);
        Assert.AreEqual("Cheap", affordable[0].Name);
    }

    [Test]
    public void WhatCanIBuy_ExcludesOutOfStock()
    {
        var item = new Consumable("Зелье", 0, new Price(10, CurrencyType.Coins), Rarity.Common, "Heal");
        var shop = MakeShop(item);
        Assert.AreEqual(0, shop.WhatCanIBuy(new Wallet(100, 300)).Count);
    }
}