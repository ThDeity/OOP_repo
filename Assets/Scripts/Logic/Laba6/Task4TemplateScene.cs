using UnityEngine;

public sealed class Task4TemplateScene : MonoBehaviour
{
    private Trader _trader;
    private Wallet _wallet;
    private ShopItem _item;

    private readonly PurchaseDealRoutine _buyRoutine = new PurchaseDealRoutine();
    private readonly SaleDealRoutine _sellRoutine = new SaleDealRoutine();

    private string _message = "";

    private void Start()
    {
        _wallet = new Wallet(500, 1000);
        _trader = new Trader(_wallet);
        _trader.TryFire(TraderEvent.OpenBargaining);

        _item = new Weapon(
            "Меч",
            2,
            new Price(100, CurrencyType.Coins),
            Rarity.Common,
            10);

        _trader.AddItem(_item);
    }

    private void Perform(DealRoutine routine, Price price)
    {
        _trader.Trace.Clear();
        routine.Perform(_trader, _item, _wallet, price);
        _message = string.Join(" -> ", _trader.Trace);
    }

    private void OnGUI()
    {
        GUILayout.Label("Задание 4. Шаблонный метод");
        GUILayout.Label($"Монеты: {_wallet.Balance}, Меч: {_item.Amount}");
        GUILayout.Label($"Состояние: {_trader.State.Name}");
        GUILayout.Label("Порядок шагов: " + _message);

        if (GUILayout.Button("Покупка"))
            Perform(_buyRoutine, _trader.GetPrice(_item));

        if (GUILayout.Button("Продажа"))
            Perform(_sellRoutine, new Price(80, CurrencyType.Coins));
    }
}