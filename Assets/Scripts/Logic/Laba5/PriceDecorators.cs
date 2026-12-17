using System;
using System.Collections.Generic;

public abstract class PriceModifierDecorator : IPriceModifier
{
    protected readonly IPriceModifier Inner;

    protected PriceModifierDecorator(IPriceModifier inner)
    {
        Inner = inner ?? new NoPriceModifier();
    }

    public abstract Price Apply(ShopItem item, Price basePrice);
}

public sealed class SeasonalDiscountDecorator : PriceModifierDecorator
{
    private readonly int _percent;

    public SeasonalDiscountDecorator(IPriceModifier inner, int percent)
        : base(inner)
    {
        if (percent < 0 || percent > 100)
            throw new ArgumentOutOfRangeException(nameof(percent));

        _percent = percent;
    }

    public override Price Apply(ShopItem item, Price basePrice)
    {
        Price price = Inner.Apply(item, basePrice);
        int newAmount = price.Amount * (100 - _percent) / 100;
        return price.WithAmount(newAmount);
    }
}

public sealed class CouponDecorator : PriceModifierDecorator
{
    private readonly int _discountAmount;

    public CouponDecorator(IPriceModifier inner, int discountAmount)
        : base(inner)
    {
        if (discountAmount < 0)
            throw new ArgumentOutOfRangeException(nameof(discountAmount));

        _discountAmount = discountAmount;
    }

    public override Price Apply(ShopItem item, Price basePrice)
    {
        Price price = Inner.Apply(item, basePrice);
        int newAmount = Math.Max(0, price.Amount - _discountAmount);
        return price.WithAmount(newAmount);
    }
}

public sealed class RarityMarkupDecorator : PriceModifierDecorator
{
    private static readonly Dictionary<Rarity, int> MarkupPercent =
        new Dictionary<Rarity, int>
        {
            { Rarity.Common, 0 },
            { Rarity.Rare, 25 },
            { Rarity.Epic, 50 }
        };

    public RarityMarkupDecorator(IPriceModifier inner)
        : base(inner)
    {
    }

    public override Price Apply(ShopItem item, Price basePrice)
    {
        Price price = Inner.Apply(item, basePrice);

        if (!MarkupPercent.TryGetValue(item.Rarity, out int percent))
            percent = 0;

        int newAmount = price.Amount + price.Amount * percent / 100;
        return price.WithAmount(newAmount);
    }
}