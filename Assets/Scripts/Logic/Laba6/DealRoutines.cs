using System;

public abstract class DealRoutine
{
    // Скелет не virtual — наследник не может подменить порядок.
    public void Perform(Trader trader, ShopItem item, Wallet wallet, Price price)
    {
        if (trader == null) throw new ArgumentNullException(nameof(trader));
        if (item == null) throw new ArgumentNullException(nameof(item));
        if (wallet == null) throw new ArgumentNullException(nameof(wallet));

        if (!CanPerform(trader, item, wallet, price))
        {
            OnRejected(trader);
            return;
        }

        WriteOff(trader, item, wallet, price);
        Issue(trader, item, wallet, price);
        Log(trader, item, price);
        PlaySound(trader, item);
    }

    protected abstract bool CanPerform(Trader trader, ShopItem item, Wallet wallet, Price price);
    protected abstract void WriteOff(Trader trader, ShopItem item, Wallet wallet, Price price);
    protected abstract void Issue(Trader trader, ShopItem item, Wallet wallet, Price price);

    protected virtual void Log(Trader trader, ShopItem item, Price price)
    {
        trader.Trace.Add("log");
        trader.LastMessage = "Сделка";
    }

    protected virtual void PlaySound(Trader trader, ShopItem item)
    {
        trader.Trace.Add("sound");
        trader.LastSound = "coin";
    }

    protected virtual void OnRejected(Trader trader)
    {
        trader.Trace.Add("rejected");
        trader.LastMessage = "Сделка отклонена";
    }
}

public sealed class PurchaseDealRoutine : DealRoutine
{
    protected override bool CanPerform(Trader trader, ShopItem item, Wallet wallet, Price price)
    {
        return trader.CanBuy && item.Amount > 0 && wallet.CanSpend(price);
    }

    protected override void WriteOff(Trader trader, ShopItem item, Wallet wallet, Price price)
    {
        trader.Trace.Add("writeoff");
        wallet.Spend(price);
    }

    protected override void Issue(Trader trader, ShopItem item, Wallet wallet, Price price)
    {
        trader.Trace.Add("issue");
        item.ChangeAmount(-1);
    }
}

public sealed class SaleDealRoutine : DealRoutine
{
    protected override bool CanPerform(Trader trader, ShopItem item, Wallet wallet, Price price)
    {
        return trader.CanBuy && price.Amount > 0;
    }

    protected override void WriteOff(Trader trader, ShopItem item, Wallet wallet, Price price)
    {
        trader.Trace.Add("writeoff");
        wallet.Add(price);
    }

    protected override void Issue(Trader trader, ShopItem item, Wallet wallet, Price price)
    {
        trader.Trace.Add("issue");
        item.ChangeAmount(+1);
    }

    // Переопределяется только в одном наследнике.
    protected override void Log(Trader trader, ShopItem item, Price price)
    {
        trader.Trace.Add("log");
        trader.LastMessage = "Продажа";
    }
}