using System;
using UnityEngine;

public sealed class ShopView : MonoBehaviour
{
    [SerializeField] private Transform _container;
    [SerializeField] private BuyButton _buttonPrefab;

    public void Build(IShopService shop, Wallet wallet)
    {
        if (shop == null) throw new ArgumentNullException(nameof(shop));
        if (wallet == null) throw new ArgumentNullException(nameof(wallet));
        if (_buttonPrefab == null) throw new InvalidOperationException("Не задан _buttonPrefab");
        if (_container == null) throw new InvalidOperationException("Не задан _container");

        for (int i = _container.childCount - 1; i >= 0; i--)
            Destroy(_container.GetChild(i).gameObject);

        foreach (var item in shop.Items)
        {
            var btn = Instantiate(_buttonPrefab, _container);
            btn.Init(shop, wallet, item, shop.GetFinalPrice(item));
        }
    }
}