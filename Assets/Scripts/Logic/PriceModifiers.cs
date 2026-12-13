using System;
using System.Collections.Generic;

public sealed class NoPriceModifier : IPriceModifier
{
    public Price Apply(ShopItem item, Price basePrice) => basePrice;
}

public sealed class PercentDiscountPriceModifier : IPriceModifier
{
    private readonly int _percent;

    public PercentDiscountPriceModifier(int percent)
    {
        if (percent < 0 || percent > 100)
            throw new ArgumentOutOfRangeException(nameof(percent));

        _percent = percent;
    }

    public Price Apply(ShopItem item, Price basePrice)
    {
        int newAmount = basePrice.Amount * (100 - _percent) / 100;
        return basePrice.WithAmount(newAmount);
    }
}

public sealed class RarityMarkupPriceModifier : IPriceModifier
{
    private static readonly Dictionary<Rarity, int> MarkupPercent = 
        new Dictionary<Rarity, int>
        {
            { Rarity.Common, 0 },
            { Rarity.Rare, 25 },
            { Rarity.Epic, 50 }
        };

    public Price Apply(ShopItem item, Price basePrice)
    {
        if (!MarkupPercent.TryGetValue(item.Rarity, out int percent))
            percent = 0;

        int newAmount = basePrice.Amount + basePrice.Amount * percent / 100;
        return basePrice.WithAmount(newAmount);
    }
}