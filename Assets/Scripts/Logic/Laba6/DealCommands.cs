using System;
using System.Collections.Generic;

public interface ICommand
{
    string Description { get; }
    void Execute();
    void Undo();
}

public sealed class CommandJournal
{
    private readonly List<ICommand> _history = new List<ICommand>();

    public int Count => _history.Count;

    public void Execute(ICommand command)
    {
        if (command == null) throw new ArgumentNullException(nameof(command));
        command.Execute();
        _history.Add(command);
    }

    public bool UndoLast()
    {
        if (_history.Count == 0)
            return false;

        int last = _history.Count - 1;
        var command = _history[last];
        _history.RemoveAt(last);
        command.Undo();
        return true;
    }

    public void UndoAll()
    {
        while (UndoLast()) { }
    }

    public void Clear()
    {
        _history.Clear();
    }
}

internal static class CommandMoney
{
    public static void AddIfPositive(Wallet wallet, Price price)
    {
        if (price.Amount > 0)
            wallet.Add(price);
    }

    public static void SpendIfPositive(Wallet wallet, Price price)
    {
        if (price.Amount > 0)
            wallet.Spend(price);
    }
}

public sealed class BuyCommand : ICommand
{
    private readonly Trader _trader;
    private readonly ShopItem _item;
    private readonly Wallet _wallet;
    private readonly Price _price;

    public BuyCommand(Trader trader, ShopItem item, Wallet wallet, Price price)
    {
        _trader = trader ?? throw new ArgumentNullException(nameof(trader));
        _item = item ?? throw new ArgumentNullException(nameof(item));
        _wallet = wallet ?? throw new ArgumentNullException(nameof(wallet));
        _price = price;
    }

    public string Description => $"Покупка: {_item.Name} за {_price}";

    public void Execute()
    {
        if (!_trader.CanBuy)
            throw new InvalidOperationException("Покупка разрешена только в состоянии торга");

        if (_item.Amount <= 0)
            throw new InvalidOperationException("Товар закончился");

        if (!_wallet.CanSpend(_price))
            throw new InvalidOperationException("Недостаточно средств");

        _wallet.Spend(_price);
        _item.ChangeAmount(-1);
    }

    public void Undo()
    {
        _item.ChangeAmount(+1);
        CommandMoney.AddIfPositive(_wallet, _price);
    }
}

public sealed class SellCommand : ICommand
{
    private readonly Trader _trader;
    private readonly ShopItem _item;
    private readonly Wallet _wallet;
    private readonly Price _price;

    public SellCommand(Trader trader, ShopItem item, Wallet wallet, Price price)
    {
        _trader = trader ?? throw new ArgumentNullException(nameof(trader));
        _item = item ?? throw new ArgumentNullException(nameof(item));
        _wallet = wallet ?? throw new ArgumentNullException(nameof(wallet));
        _price = price;
    }

    public string Description => $"Продажа: {_item.Name} за {_price}";

    public void Execute()
    {
        if (!_trader.CanBuy)
            throw new InvalidOperationException("Сделка разрешена только в состоянии торга");

        CommandMoney.AddIfPositive(_wallet, _price);
        _item.ChangeAmount(+1);
    }

    public void Undo()
    {
        _item.ChangeAmount(-1);
        CommandMoney.SpendIfPositive(_wallet, _price);
    }
}

public sealed class ExchangeCommand : ICommand
{
    private readonly Trader _trader;
    private readonly ShopItem _giveItem;
    private readonly ShopItem _receiveItem;
    private readonly Wallet _wallet;
    private readonly Price _payment;

    public ExchangeCommand(
        Trader trader,
        ShopItem giveItem,
        ShopItem receiveItem,
        Wallet wallet,
        Price payment)
    {
        _trader = trader ?? throw new ArgumentNullException(nameof(trader));
        _giveItem = giveItem ?? throw new ArgumentNullException(nameof(giveItem));
        _receiveItem = receiveItem ?? throw new ArgumentNullException(nameof(receiveItem));
        _wallet = wallet ?? throw new ArgumentNullException(nameof(wallet));
        _payment = payment;
    }

    public string Description => $"Обмен: {_giveItem.Name} -> {_receiveItem.Name}";

    public void Execute()
    {
        if (!_trader.CanBuy)
            throw new InvalidOperationException("Обмен разрешён только в состоянии торга");

        if (_receiveItem.Amount <= 0)
            throw new InvalidOperationException("Нет предмета для выдачи");

        CommandMoney.SpendIfPositive(_wallet, _payment);
        _giveItem.ChangeAmount(+1);
        _receiveItem.ChangeAmount(-1);
    }

    public void Undo()
    {
        _receiveItem.ChangeAmount(+1);
        _giveItem.ChangeAmount(-1);
        CommandMoney.AddIfPositive(_wallet, _payment);
    }
}

public sealed class PremiumBuyCommand : ICommand
{
    private readonly Trader _trader;
    private readonly ShopItem _item;
    private readonly Wallet _wallet;
    private readonly Price _price;

    public PremiumBuyCommand(Trader trader, ShopItem item, Wallet wallet, Price price)
    {
        _trader = trader ?? throw new ArgumentNullException(nameof(trader));
        _item = item ?? throw new ArgumentNullException(nameof(item));
        _wallet = wallet ?? throw new ArgumentNullException(nameof(wallet));
        _price = price;
    }

    public string Description => $"Покупка за премиум: {_item.Name} за {_price}";

    public void Execute()
    {
        if (!_trader.CanBuy)
            throw new InvalidOperationException("Покупка разрешена только в состоянии торга");

        if (_item.Amount <= 0)
            throw new InvalidOperationException("Товар закончился");

        if (!_wallet.CanSpend(_price))
            throw new InvalidOperationException("Недостаточно премиум-валюты");

        _wallet.Spend(_price);
        _item.ChangeAmount(-1);
    }

    public void Undo()
    {
        _item.ChangeAmount(+1);
        CommandMoney.AddIfPositive(_wallet, _price);
    }
}

public sealed class CompositeCommand : ICommand
{
    private readonly List<ICommand> _children;

    public CompositeCommand(params ICommand[] children)
    {
        _children = new List<ICommand>(children);
    }

    public string Description => "Составная команда";

    public void Execute()
    {
        foreach (var child in _children)
            child.Execute();
    }

    public void Undo()
    {
        for (int i = _children.Count - 1; i >= 0; i--)
            _children[i].Undo();
    }
}