using System;
using UnityEngine;

public sealed class Task3CommandScene : MonoBehaviour
{
    private Trader _trader;
    private Wallet _wallet;
    private ShopItem _sword;
    private ShopItem _potion;
    private CommandJournal _journal;
    private string _message = "";

    private void Start()
    {
        _wallet = new Wallet(500, 1000);
        _wallet.Add(new Price(100, CurrencyType.Premium));

        _trader = new Trader(_wallet);
        _trader.TryFire(TraderEvent.OpenBargaining);

        _sword = new Weapon(
            "Меч",
            3,
            new Price(100, CurrencyType.Coins),
            Rarity.Common,
            10);

        _potion = new Consumable(
            "Зелье",
            5,
            new Price(50, CurrencyType.Coins),
            Rarity.Common,
            "heal");

        _trader.AddItem(_sword);
        _trader.AddItem(_potion);
        _journal = new CommandJournal();
    }

    private void Run(ICommand command)
    {
        try
        {
            _journal.Execute(command);
            _message = "Выполнено: " + command.Description;
        }
        catch (Exception e)
        {
            _message = "Ошибка: " + e.Message;
        }
    }

    private void OnGUI()
    {
        GUILayout.Label("Задание 3. Команды сделок");
        GUILayout.Label($"Монеты: {_wallet.Balance}, премиум: {_wallet.PremiumBalance}");
        GUILayout.Label($"Меч: {_sword.Amount}, Зелье: {_potion.Amount}");
        GUILayout.Label($"Состояние: {_trader.State.Name}");
        GUILayout.Label($"Журнал: {_journal.Count} команд");
        GUILayout.Label(_message);

        if (GUILayout.Button("Купить меч"))
            Run(new BuyCommand(_trader, _sword, _wallet, _trader.GetPrice(_sword)));

        if (GUILayout.Button("Продать меч"))
            Run(new SellCommand(_trader, _sword, _wallet, new Price(40, CurrencyType.Coins)));

        if (GUILayout.Button("Обменять зелье на меч"))
            Run(new ExchangeCommand(_trader, _potion, _sword, _wallet, new Price(10, CurrencyType.Coins)));

        if (GUILayout.Button("Купить меч за премиум"))
            Run(new PremiumBuyCommand(_trader, _sword, _wallet, new Price(10, CurrencyType.Premium)));

        if (GUILayout.Button("Составная: купить + продать"))
        {
            Run(new CompositeCommand(
                new BuyCommand(_trader, _sword, _wallet, _trader.GetPrice(_sword)),
                new SellCommand(_trader, _sword, _wallet, new Price(40, CurrencyType.Coins))));
        }

        if (GUILayout.Button("Отменить последнюю"))
            _message = _journal.UndoLast() ? "Отменено" : "Журнал пуст";

        if (GUILayout.Button("Отменить всё"))
        {
            _journal.UndoAll();
            _message = "Отменено всё";
        }

        if (GUILayout.Button("Очистить журнал"))
        {
            _journal.Clear();
            _message = "Журнал очищен";
        }
    }
}