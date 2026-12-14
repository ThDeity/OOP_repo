using UnityEngine;

public sealed class ShopSceneComposition : MonoBehaviour
{
    [Header("Конфигурации товаров")]
    [SerializeField] private ShopItemConfig[] _configs;

    [Header("Кошелёк игрока")]
    [SerializeField] private int _startCoins = 100;
    [SerializeField] private int _maxCoins = 1000;

    [Header("UI")]
    [SerializeField] private ShopView _shopView;
    [SerializeField] private CoinsLabel _coinsLabel;

    private void Start()
    {
        // 1. Кошелёк
        var wallet = new Wallet(_startCoins, _maxCoins);

        // 2. Механика
        var shop = new Shop(new NoPriceModifier());
        var service = new ShopService(shop);

        // 3. Фабрика + регистрация конфигураций
        var factory = new ShopItemFactory(shop);
        foreach (var cfg in _configs)
            factory.Register(cfg);

        // 4. Создание товаров (фабрикой)
        foreach (var cfg in _configs)
            factory.Create(cfg.Id);

        // 5. UI
        _coinsLabel.Init(wallet);
        _shopView.Build(service, wallet);
    }
}