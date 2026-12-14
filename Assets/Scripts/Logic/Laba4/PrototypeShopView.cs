using System;
using UnityEngine;

public sealed class PrototypeShopView : MonoBehaviour
{
    [Header("Образец")]
    [SerializeField] private ItemPrototypeConfig _prototype;

    [Header("Вариации цены")]
    [SerializeField] private int[] _priceOverrides = { 40, 60, 80 };

    [Header("UI")]
    [SerializeField] private ShopView _shopView;
    [SerializeField] private CoinsLabel _coinsLabel;
    [SerializeField] private UnityEngine.UI.Text _infoText;

    [Header("Кошелёк")]
    [SerializeField] private int _startCoins = 500;
    [SerializeField] private int _maxCoins = 9999;

    private Shop _shop;
    private IShopService _service;
    private Wallet _wallet;

    private void Start()
    {
        if (_prototype == null)
            throw new InvalidOperationException("Не задан _prototype (ScriptableObject-образец)");

        _wallet = new Wallet(_startCoins, _maxCoins);
        _shop = new Shop(new NoPriceModifier());
        _service = new ShopService(_shop);

        // Один образец → N независимых копий с разной ценой
        var baseProto = _prototype.CreatePrototype();

        foreach (var price in _priceOverrides)
        {
            var copy = baseProto.WithPrice(price);
            _shop.AddItem(new GenericItem(
                copy.Name, 1, copy.BasePrice, copy.Rarity, copy.Effect, copy.Icon));
        }

        _coinsLabel.Init(_wallet);
        _shopView.Build(_service, _wallet);
        _infoText.text = $"Создано из одного образца: {_priceOverrides.Length} копий";
    }
}