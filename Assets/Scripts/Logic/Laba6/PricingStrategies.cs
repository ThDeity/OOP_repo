using System.Collections.Generic;

public interface ITraderPricingStrategy
{
    string Name { get; }
    Price Calculate(ShopItem item);
}

public sealed class FixedPriceStrategy : ITraderPricingStrategy
{
    public string Name => "Фиксированная цена";

    public Price Calculate(ShopItem item) => item.BasePrice;
}

public sealed class ReputationDiscountStrategy : ITraderPricingStrategy
{
    private readonly int _discountPercent;

    public ReputationDiscountStrategy(int discountPercent)
    {
        if (discountPercent < 0 || discountPercent > 100)
            throw new System.ArgumentOutOfRangeException(nameof(discountPercent));

        _discountPercent = discountPercent;
    }

    public string Name => $"Скидка за репутацию {_discountPercent}%";

    public Price Calculate(ShopItem item)
    {
        int amount = item.BasePrice.Amount * (100 - _discountPercent) / 100;
        return item.BasePrice.WithAmount(amount);
    }
}

public sealed class RarityMarkupStrategy : ITraderPricingStrategy
{
    private static readonly Dictionary<Rarity, int> MarkupPercent =
        new Dictionary<Rarity, int>
        {
            { Rarity.Common, 0 },
            { Rarity.Rare, 25 },
            { Rarity.Epic, 50 }
        };

    public string Name => "Наценка за редкость";

    public Price Calculate(ShopItem item)
    {
        if (!MarkupPercent.TryGetValue(item.Rarity, out int percent))
            percent = 0;

        int amount = item.BasePrice.Amount + item.BasePrice.Amount * percent / 100;
        return item.BasePrice.WithAmount(amount);
    }
}