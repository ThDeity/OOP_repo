using System;

public sealed class Upgrade : ShopItem
{
    public string Target { get; }
    public int Level { get; private set; }

    public Upgrade(
        string name,
        int amount,
        Price basePrice,
        Rarity rarity,
        string target,
        IPriceModifier priceRule = null,
        IAvailabilityLimit availability = null)
        : base(name, amount, basePrice, rarity, priceRule, availability)
    {
        if (string.IsNullOrWhiteSpace(target))
            throw new ArgumentException("Target can't be blank", nameof(target));

        Target = target;
    }

    protected override void OnPurchased(Wallet wallet)
    {
        Level++;
    }
}