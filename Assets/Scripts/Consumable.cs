using System;

public sealed class Consumable : ShopItem
{
    public string Effect { get; }
    public int PurchasedCount { get; private set; }

    public Consumable(
        string name,
        int amount,
        Price basePrice,
        Rarity rarity,
        string effect,
        IPriceModifier priceRule = null,
        IAvailabilityLimit availability = null)
        : base(name, amount, basePrice, rarity, priceRule, availability)
    {
        if (string.IsNullOrWhiteSpace(effect))
            throw new ArgumentException("Effect can't be blank", nameof(effect));

        Effect = effect;
    }

    protected override void OnPurchased(Wallet wallet)
    {
        PurchasedCount++;
    }
}