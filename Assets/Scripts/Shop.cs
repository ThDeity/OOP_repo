using System;
using System.Collections.Generic;

public class Shop
{
    private readonly List<ShopItem> _items = new List<ShopItem>();
    private readonly IPriceModifier _priceModifier;

    public Shop(IPriceModifier priceModifier = null)
    {
        _priceModifier = priceModifier ?? new NoPriceModifier();
    }

    public ShopItem[] GetItems()
    {
        ShopItem[] copy = new ShopItem[_items.Count];
        _items.CopyTo(copy);
        return copy;
    }

    public void AddItem(ShopItem item)
    {
        if (item == null)
            throw new ArgumentNullException(nameof(item));

        _items.Add(item);
    }

    public bool BuyItem(string itemName, Wallet wallet)
    {
        if (wallet == null)
            throw new ArgumentNullException(nameof(wallet));

        ShopItem item = GetItemByName(itemName);
        if (item == null)
            return false;

        Price finalPrice = GetFinalPrice(item);
        return item.TryPurchase(wallet, finalPrice);
    }

    public ShopItem GetItemByName(string name)
    {
        foreach (ShopItem item in _items)
        {
            if (item.Name == name)
                return item;
        }

        return null;
    }

    public Price GetFinalPrice(ShopItem item)
    {
        if (item == null)
            throw new ArgumentNullException(nameof(item));

        Price afterItemRule = item.PriceRule.Apply(item, item.BasePrice);
        return _priceModifier.Apply(item, afterItemRule);
    }

    public int GetFullPrice(CurrencyType currency = CurrencyType.Coins)
    {
        int sum = 0;

        foreach (ShopItem item in _items)
        {
            Price finalPrice = GetFinalPrice(item);

            if (finalPrice.Currency == currency)
                sum += finalPrice.Amount * item.Amount;
        }

        return sum;
    }

    public List<ShopItem> WhatCanIBuy(Wallet wallet)
    {
        if (wallet == null)
            throw new ArgumentNullException(nameof(wallet));

        List<ShopItem> result = new List<ShopItem>();

        foreach (ShopItem item in _items)
        {
            Price finalPrice = GetFinalPrice(item);

            if (item.CanBuy(wallet, finalPrice))
                result.Add(item);
        }

        return result;
    }
}