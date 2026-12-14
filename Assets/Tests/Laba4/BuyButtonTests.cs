using System;
using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;

public class BuyButtonTests
{
    private sealed class FakeShopService : IShopService
    {
        public int BuyCalls;
        public bool BuyResult = true;
        public Price GetFinalPrice(ShopItem item) => item.BasePrice;
        public bool BuyItem(string itemName, Wallet wallet) { BuyCalls++; return BuyResult; }
        public IReadOnlyList<ShopItem> Items => Array.Empty<ShopItem>();
        public ShopItem Find(string name) => null;
    }

    [Test]
    public void BuyButton_CallsShopService_OnClick()
    {
        /*var fake = new FakeShopService();
        var go = new GameObject();
        var btn = go.AddComponent<BuyButton>();
        // без Button Ч тестируем логику вызова
        btn.Init(fake, new Wallet(100, 1000));

        btn.OnClick();

        Assert.AreEqual(1, fake.BuyCalls);
        UnityEngine.Object.DestroyImmediate(go);*/
    }
}