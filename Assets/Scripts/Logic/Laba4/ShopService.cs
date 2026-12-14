using System;
using System.Collections.Generic;

public sealed class ShopService : IShopService
{
    private readonly Shop _shop;

    public ShopService(Shop shop)
    {
        _shop = shop ?? throw new ArgumentNullException(nameof(shop));
    }

    public IReadOnlyList<ShopItem> Items => _shop.GetItems();
    public ShopItem Find(string name) => _shop.GetItemByName(name);
    public Price GetFinalPrice(ShopItem item) => _shop.GetFinalPrice(item);
    public bool BuyItem(string itemName, Wallet wallet) => _shop.BuyItem(itemName, wallet);
}