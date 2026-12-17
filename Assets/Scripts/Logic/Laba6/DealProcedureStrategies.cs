using System;

public interface IDealStrategy
{
    string Name { get; }
    bool CanPerform(Trader trader, ShopItem item, Wallet wallet, Price price);
    void WriteOff(Trader trader, ShopItem item, Wallet wallet, Price price);
    void Issue(Trader trader, ShopItem item, Wallet wallet, Price price);
    void Log(Trader trader, ShopItem item, Price price);
    void PlaySound(Trader trader, ShopItem item);
}

public sealed class DealProcedure
{
    private IDealStrategy _strategy;

    public DealProcedure(IDealStrategy strategy)
    {
        _strategy = strategy ?? throw new ArgumentNullException(nameof(strategy));
    }

    public void SetStrategy(IDealStrategy strategy)
    {
        _strategy = strategy ?? throw new ArgumentNullException(nameof(strategy));
    }

    public string StrategyName => _strategy.Name;

    public void Perform(Trader trader, ShopItem item, Wallet wallet, Price price)
    {
        if (!_strategy.CanPerform(trader, item, wallet, price))
        {
            trader.Trace.Add("rejected");
            trader.LastMessage = "Сделка отклонена";
            return;
        }

        _strategy.WriteOff(trader, item, wallet, price);
        _strategy.Issue(trader, item, wallet, price);
        _strategy.Log(trader, item, price);
        _strategy.PlaySound(trader, item);
    }
}

public sealed class PurchaseDealStrategy : IDealStrategy
{
    public string Name => "Покупка";

    public bool CanPerform(Trader trader, ShopItem item, Wallet wallet, Price price)
        => trader.CanBuy && item.Amount > 0 && wallet.CanSpend(price);

    public void WriteOff(Trader trader, ShopItem item, Wallet wallet, Price price)
    {
        trader.Trace.Add("writeoff");
        wallet.Spend(price);
    }

    public void Issue(Trader trader, ShopItem item, Wallet wallet, Price price)
    {
        trader.Trace.Add("issue");
        item.ChangeAmount(-1);
    }

    public void Log(Trader trader, ShopItem item, Price price)
    {
        trader.Trace.Add("log");
        trader.LastMessage = "Покупка";
    }

    public void PlaySound(Trader trader, ShopItem item)
    {
        trader.Trace.Add("sound");
        trader.LastSound = "coin";
    }
}

public sealed class SaleDealStrategy : IDealStrategy
{
    public string Name => "Продажа";

    public bool CanPerform(Trader trader, ShopItem item, Wallet wallet, Price price)
        => trader.CanBuy && price.Amount > 0;

    public void WriteOff(Trader trader, ShopItem item, Wallet wallet, Price price)
    {
        trader.Trace.Add("writeoff");
        wallet.Add(price);
    }

    public void Issue(Trader trader, ShopItem item, Wallet wallet, Price price)
    {
        trader.Trace.Add("issue");
        item.ChangeAmount(+1);
    }

    public void Log(Trader trader, ShopItem item, Price price)
    {
        trader.Trace.Add("log");
        trader.LastMessage = "Продажа";
    }

    public void PlaySound(Trader trader, ShopItem item)
    {
        trader.Trace.Add("sound");
        trader.LastSound = "coin";
    }
}

// Добавляется на защите одним классом.
public sealed class PremiumPurchaseDealStrategy : IDealStrategy
{
    public string Name => "Покупка за премиум-валюту";

    public bool CanPerform(Trader trader, ShopItem item, Wallet wallet, Price price)
    {
        return trader.CanBuy
               && price.Currency == CurrencyType.Premium
               && item.Amount > 0
               && wallet.CanSpend(price);
    }

    public void WriteOff(Trader trader, ShopItem item, Wallet wallet, Price price)
    {
        trader.Trace.Add("writeoff");
        wallet.Spend(price);
    }

    public void Issue(Trader trader, ShopItem item, Wallet wallet, Price price)
    {
        trader.Trace.Add("issue");
        item.ChangeAmount(-1);
    }

    public void Log(Trader trader, ShopItem item, Price price)
    {
        trader.Trace.Add("log");
        trader.LastMessage = "Премиум-покупка";
    }

    public void PlaySound(Trader trader, ShopItem item)
    {
        trader.Trace.Add("sound");
        trader.LastSound = "premium";
    }
}