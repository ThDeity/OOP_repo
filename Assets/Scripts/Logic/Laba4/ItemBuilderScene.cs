using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public sealed class ItemBuilderScene : MonoBehaviour
{
    [Header("Витрина (UI)")]
    [SerializeField] private ShopView _shopView;
    [SerializeField] private CoinsLabel _coinsLabel;

    [Header("Форма сборки")]
    [SerializeField] private InputField _nameInput;
    [SerializeField] private InputField _priceInput;
    [SerializeField] private Dropdown _rarityDropdown;
    [SerializeField] private InputField _effectInput;
    [SerializeField] private Button _buildButton;

    [Header("Сообщение об ошибке")]
    [SerializeField] private Text _errorText;

    [Header("Данные")]
    [SerializeField] private Sprite _defaultIcon;

    [Header("Кошелёк")]
    [SerializeField] private int _startCoins = 500;
    [SerializeField] private int _maxCoins = 9999;

    private Shop _shop;
    private IShopService _service;
    private Wallet _wallet;

    private void Start()
    {
        _wallet = new Wallet(_startCoins, _maxCoins);
        _shop = new Shop(new NoPriceModifier());
        _service = new ShopService(_shop);

        _rarityDropdown.ClearOptions();
        _rarityDropdown.AddOptions(new List<string> { "Common", "Rare", "Epic" });

        _buildButton.onClick.AddListener(OnBuild);

        _coinsLabel.Init(_wallet);
        _shopView.Build(_service, _wallet);
        _errorText.text = string.Empty;
    }

    private void OnBuild()
    {
        try
        {
            var builder = new ItemBuilder()
                .WithName(_nameInput.text)
                .WithRarity((Rarity)_rarityDropdown.value)
                .WithEffect(_effectInput.text)
                .WithIcon(_defaultIcon);

            // Если поле цены пустое — НЕ передаём WithPrice,
            // чтобы Build() сам бросил "Нельзя собрать предмет без цены"
            if (int.TryParse(_priceInput.text, out int price))
                builder.WithPrice(new Price(price, CurrencyType.Coins));

            var item = builder.Build();
            _shop.AddItem(item);

            _shopView.Build(_service, _wallet);
            _errorText.text = string.Empty;
            ClearInputs();
        }
        catch (Exception e)
        {
            _errorText.text = "Ошибка сборки: " + e.Message;
        }
    }

    private void ClearInputs()
    {
        _nameInput.text = string.Empty;
        _priceInput.text = string.Empty;
        _effectInput.text = string.Empty;
        _rarityDropdown.value = 0;
    }
}