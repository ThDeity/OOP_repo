public interface IShopItemFactory
{
    void Register(ShopItemConfig config);
    ShopItem Create(string id);
}