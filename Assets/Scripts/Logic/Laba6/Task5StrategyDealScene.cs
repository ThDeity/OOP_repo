using UnityEngine;

public sealed class Task5StrategyDealScene : MonoBehaviour
{
    private Trader _trader;
    private Wallet _wallet;
    private ShopItem _item;
    private DealProcedure _procedure;

    private IDealStrategy[] _strategies;
    private IDealStrategy _current;

    private string _message = "";

    private void Start()
    {
        _wallet = new Wallet(500, 1000);
        _wallet.Add(new Price(100, CurrencyType.Premium));

        _trader = new Trader(_wallet);
        _trader.TryFire(TraderEvent.OpenBargaining);

        _item = new Weapon(
            "Меч",
            2,
            new Price(100, CurrencyType.Coins),
            Rarity.Common,
            10);

        _trader.AddItem(_item);

        _strategies = new IDealStrategy[]
        {
            new PurchaseDealStrategy(),
            new SaleDealStrategy(),
            new PremiumPurchaseDealStrategy()
        };

        _current = _strategies[0];
        _procedure = new DealProcedure(_current);
    }

    private void Perform()
    {
        Price price = _current is PremiumPurchaseDealStrategy
            ? new Price(10, CurrencyType.Premium)
            : _trader.GetPrice(_item);

        _trader.Trace.Clear();
        _procedure.Perform(_trader, _item, _wallet, price);
        _message = string.Join(" -> ", _trader.Trace);
    }

    private void OnGUI()
    {
        GUILayout.Label("Задание 5. Стратегия процедуры сделки");
        GUILayout.Label($"Стратегия: {_procedure.StrategyName}");
        GUILayout.Label($"Монеты: {_wallet.Balance}, премиум: {_wallet.PremiumBalance}");
        GUILayout.Label($"Меч: {_item.Amount}");
        GUILayout.Label("Порядок шагов: " + _message);

        foreach (var strategy in _strategies)
        {
            if (GUILayout.Button(strategy.Name))
            {
                _current = strategy;
                _procedure.SetStrategy(strategy);
            }
        }

        if (GUILayout.Button("Выполнить сделку"))
            Perform();
    }
}