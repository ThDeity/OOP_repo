using UnityEngine;
using UnityEngine.UI;

public sealed class ShopAdapterScene : MonoBehaviour
{
    public TextAsset catalogJson;
    public Text output;

    private Shop _shop;
    private Wallet _wallet;

    private void Start()
    {
        _wallet = new Wallet(2000, 5000);
        _shop = new Shop();

        IShopCatalog catalog = new JsonShopCatalogAdapter(catalogJson);
        foreach (var entry in catalog.GetEntries())
            _shop.AddItem(entry.Item);

        Refresh();
    }

    private void Refresh()
    {
        var text = $"Wallet: {_wallet.Balance} coins\n";

        foreach (var item in _shop.GetItems())
        {
            Price finalPrice = _shop.GetFinalPrice(item);
            text += $"{item.Name} | base={item.BasePrice} | final={finalPrice} | stock={item.Amount}\n";
        }

        output.text = text;
    }
}