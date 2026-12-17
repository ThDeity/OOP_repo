using System;
using UnityEngine;

public sealed class PurchaseResult
{
    public bool Success { get; }
    public string Message { get; }
    public ShopItem Item { get; }
    public Price Price { get; }
    public int BalanceAfter { get; }

    private PurchaseResult(
        bool success,
        string message,
        ShopItem item,
        Price price,
        int balanceAfter)
    {
        Success = success;
        Message = message;
        Item = item;
        Price = price;
        BalanceAfter = balanceAfter;
    }

    public static PurchaseResult Ok(ShopItem item, Price price, int balanceAfter)
    {
        return new PurchaseResult(
            true,
            $"Куплено: {item.Name} за {price}",
            item,
            price,
            balanceAfter);
    }

    public static PurchaseResult Fail(string message, int balanceAfter)
    {
        return new PurchaseResult(false, message, null, default, balanceAfter);
    }
}

public interface IPurchaseWorkflow
{
    PurchaseResult Execute(string itemName, Wallet wallet);
}

public interface IGrantService
{
    bool TryGrant(ShopItem item);
    void Rollback(ShopItem item);
}

public interface IAudioService
{
    void Play(PurchaseResult result);
}

public interface IShopView
{
    void Show(PurchaseResult result);
}

public sealed class PurchaseWorkflow : IPurchaseWorkflow
{
    private readonly Shop _shop;
    private readonly IGrantService _grant;

    public PurchaseWorkflow(Shop shop, IGrantService grant)
    {
        _shop = shop;
        _grant = grant;
    }

    public PurchaseResult Execute(string itemName, Wallet wallet)
    {
        ShopItem item = _shop.GetItemByName(itemName);

        if (item == null)
            return PurchaseResult.Fail("Товар не найден", wallet.Balance);

        Price price = _shop.GetFinalPrice(item);

        if (!item.CanBuy(wallet, price))
            return PurchaseResult.Fail("Покупка невозможна: монеты, лимит или остаток", wallet.Balance);

        if (!_grant.TryGrant(item))
            return PurchaseResult.Fail("Система выдачи предмета отказала", wallet.Balance);

        if (!_shop.BuyItem(itemName, wallet))
        {
            _grant.Rollback(item);
            return PurchaseResult.Fail("Магазин отказал в списании", wallet.Balance);
        }

        return PurchaseResult.Ok(item, price, wallet.Balance);
    }
}

public sealed class PurchaseService
{
    private readonly IPurchaseWorkflow _workflow;
    private readonly IAudioService _audio;
    private readonly IShopView _view;

    public PurchaseService(
        IPurchaseWorkflow workflow,
        IAudioService audio,
        IShopView view)
    {
        _workflow = workflow;
        _audio = audio;
        _view = view;
    }

    public PurchaseResult Purchase(string itemName, Wallet wallet)
    {
        PurchaseResult result = _workflow.Execute(itemName, wallet);
        _audio.Play(result);
        _view.Show(result);
        return result;
    }
}

public sealed class GrantService : IGrantService
{
    public string FailOnName { get; set; }

    public bool TryGrant(ShopItem item)
    {
        if (item.Name == FailOnName)
            return false;

        return true;
    }

    public void Rollback(ShopItem item)
    {
        Debug.Log($"Rollback grant: {item.Name}");
    }
}

public sealed class DebugAudioService : IAudioService
{
    public void Play(PurchaseResult result)
    {
        Debug.Log(result.Success ? "SFX: purchase success" : "SFX: purchase fail");
    }
}

public sealed class TextShopView : IShopView
{
    private readonly UnityEngine.UI.Text _text;

    public TextShopView(UnityEngine.UI.Text text)
    {
        _text = text;
    }

    public void Show(PurchaseResult result)
    {
        _text.text =
            $"Success: {result.Success}\n" +
            $"Message: {result.Message}\n" +
            $"Balance after: {result.BalanceAfter}";
    }
}