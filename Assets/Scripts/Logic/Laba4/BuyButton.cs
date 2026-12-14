using System;
using UnityEngine;
using UnityEngine.UI;

public sealed class BuyButton : MonoBehaviour
{
    [SerializeField] private Text _label;

    private IShopService _shop;
    private Wallet _wallet;
    private string _itemName;

    public void Init(IShopService shop, Wallet wallet, ShopItem item, Price finalPrice)
    {
        _shop = shop ?? throw new ArgumentNullException(nameof(shop));
        _wallet = wallet ?? throw new ArgumentNullException(nameof(wallet));
        _itemName = item?.Name ?? throw new ArgumentNullException(nameof(item));

        if (_label != null)
            _label.text = $"{item.Name} — {finalPrice}";
    }

    /// <summary>Вешается на Button.onClick в инспекторе префаба.</summary>
    public void OnClick()
    {
        if (_shop == null || _wallet == null) return;

        bool ok = _shop.BuyItem(_itemName, _wallet);
        Debug.Log(ok
            ? $"Куплено: {_itemName}. Баланс: {_wallet}"
            : $"Не удалось купить: {_itemName}. Баланс: {_wallet}");
    }
}