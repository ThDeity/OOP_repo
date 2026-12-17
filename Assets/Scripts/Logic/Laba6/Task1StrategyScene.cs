using UnityEngine;

public sealed class Task1StrategyScene : MonoBehaviour
{
    private Trader _trader;
    private ShopItem _item;
    private ITraderPricingStrategy[] _strategies;
    private int _index;

    private void Start()
    {
        var wallet = new Wallet(500, 1000);
        _trader = new Trader(wallet);

        _item = new Weapon(
            "Меч",
            10,
            new Price(100, CurrencyType.Coins),
            Rarity.Epic,
            10);

        _trader.AddItem(_item);

        _strategies = new ITraderPricingStrategy[]
        {
            new FixedPriceStrategy(),
            new ReputationDiscountStrategy(20),
            new RarityMarkupStrategy()
        };

        _trader.SetPricingStrategy(_strategies[0]);
    }

    private void OnGUI()
    {
        GUILayout.Label("Задание 1. Стратегия цены");
        GUILayout.Label($"Стратегия: {_trader.PricingStrategy.Name}");
        GUILayout.Label($"Товар: {_item.Name}, редкость: {_item.Rarity}");
        GUILayout.Label($"Базовая цена: {_item.BasePrice}");
        GUILayout.Label($"Итоговая цена: {_trader.GetPrice(_item)}");

        if (GUILayout.Button("Следующая стратегия"))
        {
            _index = (_index + 1) % _strategies.Length;
            _trader.SetPricingStrategy(_strategies[_index]);
        }

        foreach (var strategy in _strategies)
        {
            if (GUILayout.Button(strategy.Name))
                _trader.SetPricingStrategy(strategy);
        }
    }
}