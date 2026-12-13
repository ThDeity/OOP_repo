using System.Collections.Generic;

public interface IShopStorage
{
    void Add(ShopItem item);
    ShopItem Find(string name);
    IReadOnlyList<ShopItem> GetAll();
    int Count { get; }
}