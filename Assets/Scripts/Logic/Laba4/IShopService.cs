using System.Collections.Generic;

public interface IShopService
{
    IReadOnlyList<ShopItem> Items { get; }
    ShopItem Find(string name);
    Price GetFinalPrice(ShopItem item);
    bool BuyItem(string itemName, Wallet wallet);
}