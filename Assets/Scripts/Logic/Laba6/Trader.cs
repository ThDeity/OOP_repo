using System;
using System.Collections.Generic;
using Unity.IO.LowLevel.Unsafe;

public enum TraderEvent
{
    OpenBargaining,
    StartExchange,
    FinishExchange,
    CloseShop,
    StartBreak,
    EndBreak
}

public interface ITraderState
{
    string Name { get; }
    bool CanBuy { get; }
    ITraderState Handle(Trader trader, TraderEvent evt);
    ITraderState Tick(Trader trader, float dt);
}

public sealed class Trader
{
    private readonly List<ShopItem> _items = new List<ShopItem>();

    public Wallet Wallet { get; }
    public ITraderPricingStrategy PricingStrategy { get; private set; }
    public ITraderState State { get; private set; }

    public string LastMessage { get; set; } = "";
    public string LastSound { get; set; } = "";
    public List<string> Trace { get; } = new List<string>();

    public bool CanBuy => State.CanBuy;
    public IReadOnlyList<ShopItem> Items => _items;

    public Trader(Wallet wallet, ITraderPricingStrategy pricingStrategy = null)
    {
        Wallet = wallet ?? throw new ArgumentNullException(nameof(wallet));
        PricingStrategy = pricingStrategy ?? new FixedPriceStrategy();
        State = new IdleState();
    }

    public void AddItem(ShopItem item)
    {
        if (item == null) throw new ArgumentNullException(nameof(item));
        _items.Add(item);
    }

    public void SetPricingStrategy(ITraderPricingStrategy strategy)
    {
        PricingStrategy = strategy ?? throw new ArgumentNullException(nameof(strategy));
    }

    public Price GetPrice(ShopItem item)
    {
        if (item == null) throw new ArgumentNullException(nameof(item));
        return PricingStrategy.Calculate(item);
    }

    public bool TryFire(TraderEvent evt)
    {
        var next = State.Handle(this, evt);
        if (next == null)
        {
            LastMessage = $"Запрещённый переход: {State.Name} + {evt}";
            return false;
        }

        State = next;
        LastMessage = $"Переход: {evt} -> {State.Name}";
        return true;
    }

    public void Tick(float dt)
    {
        var next = State.Tick(this, dt);
        if (next != null)
            State = next;
    }

    public void ResetToIdle()
    {
        State = new IdleState();
    }
}