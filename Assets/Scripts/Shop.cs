using System;
using System.Collections.Generic;
using System.Diagnostics;

public class Shop
{
    private List<Item> _items = new List<Item>();

    public Item[] GetItems() {
        Item[] copy = new Item[_items.Count];
        _items.CopyTo(copy);

        return copy;
    }

    public void AddItem(Item item) => _items.Add(item);

    public bool BuyItem(string itemName, Wallet wallet)
    {
        if (wallet == null)
            throw new ArgumentNullException(nameof(wallet));

        Item item = GetItemByName(itemName);
        if (item == null)
            return false;
        if (item.Amount < 1)
            return false;

        wallet.Spend(item.Price);
        item.ChangeAmount(-1);
        return true;
    }

    public Item GetItemByName(string name)
    {
        Item item = null;
        _items.ForEach(x => { if (x.Name == name) item = x; });

        return item;
    }

    public int GetFullPrice()
    {
        int sum = 0;
        _items.ForEach(x => sum += x.Price * x.Amount);

        return sum;
    }

    public List<Item> WhatCanIBuy(int sum)
    {
        List<Item> items = new List<Item>();
        _items.ForEach(x => { if (x.Price < sum) items.Add(x); });

        return items;
    }
}