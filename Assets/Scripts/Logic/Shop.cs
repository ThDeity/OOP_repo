using System;
using System.Collections.Generic;

public class Shop
{
    private readonly IShopStorage _storage;
    private readonly IPriceModifier _priceModifier;
    private readonly ITimeProvider _time;
    private readonly IRandomProvider _random;
    private readonly DateTime? _saleStart;
    private readonly DateTime? _saleEnd;
    private readonly int _saleDiscountPercent;
    private readonly int _dailyDiscountMin;
    private readonly int _dailyDiscountMax;

    public Shop(
        IPriceModifier priceModifier = null,
        IShopStorage storage = null,
        ITimeProvider time = null,
        IRandomProvider random = null,
        DateTime? saleStart = null,
        DateTime? saleEnd = null,
        int saleDiscountPercent = 0,
        int dailyDiscountMin = 0,
        int dailyDiscountMax = 0)
    {
        _priceModifier = priceModifier ?? new NoPriceModifier();
        _storage = storage ?? new InMemoryShopStorage();
        _time = time ?? new SystemTimeProvider();
        _random = random ?? new SystemRandomProvider();
        _saleStart = saleStart;
        _saleEnd = saleEnd;
        _saleDiscountPercent = saleDiscountPercent;
        _dailyDiscountMin = dailyDiscountMin;
        _dailyDiscountMax = dailyDiscountMax;
    }

    public ShopItem[] GetItems()
    {
        var all = _storage.GetAll();
        var copy = new ShopItem[all.Count];
        for (int i = 0; i < all.Count; i++) copy[i] = all[i];
        return copy;
    }

    public void AddItem(ShopItem item)
    {
        if (item == null) throw new ArgumentNullException(nameof(item));
        _storage.Add(item);
    }

    public ShopItem GetItemByName(string name) => _storage.Find(name);

    public bool BuyItem(string itemName, Wallet wallet)
    {
        if (wallet == null) throw new ArgumentNullException(nameof(wallet));
        var item = _storage.Find(itemName);
        if (item == null) return false;
        return item.TryPurchase(wallet, GetFinalPrice(item));
    }

    public Price GetFinalPrice(ShopItem item)
    {
        if (item == null) throw new ArgumentNullException(nameof(item));
        var afterItem = item.PriceRule.Apply(item, item.BasePrice);
        var afterShop = _priceModifier.Apply(item, afterItem);
        return ApplyDynamicDiscounts(afterShop);
    }

    private Price ApplyDynamicDiscounts(Price price)
    {
        int amount = price.Amount;

        if (_dailyDiscountMax > _dailyDiscountMin)
        {
            int discount = _random.Next(_dailyDiscountMin, _dailyDiscountMax + 1);
            amount = amount * (100 - discount) / 100;
        }

        if (_saleStart.HasValue && _saleEnd.HasValue)
        {
            var now = _time.UtcNow;
            if (now >= _saleStart.Value && now <= _saleEnd.Value)
                amount = amount * (100 - _saleDiscountPercent) / 100;
        }

        return price.WithAmount(amount);
    }

    public int GetFullPrice(CurrencyType currency = CurrencyType.Coins)
    {
        int sum = 0;
        foreach (var item in _storage.GetAll())
        {
            var p = GetFinalPrice(item);
            if (p.Currency == currency) sum += p.Amount * item.Amount;
        }
        return sum;
    }

    public List<ShopItem> WhatCanIBuy(Wallet wallet)
    {
        if (wallet == null) throw new ArgumentNullException(nameof(wallet));
        var result = new List<ShopItem>();
        foreach (var item in _storage.GetAll())
            if (item.CanBuy(wallet, GetFinalPrice(item)))
                result.Add(item);
        return result;
    }
}