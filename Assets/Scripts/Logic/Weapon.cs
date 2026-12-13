using System;

public sealed class Weapon : ShopItem
{
    public int Damage { get; }
    public int PurchasedCount { get; private set; }

    public Weapon(
        string name,
        int amount,
        Price basePrice,
        Rarity rarity,
        int damage,
        IPriceModifier priceRule = null,
        IAvailabilityLimit availability = null)
        : base(name, amount, basePrice, rarity, priceRule, availability)
    {
        if (damage < 0)
            throw new ArgumentOutOfRangeException(nameof(damage));

        Damage = damage;
    }

    protected override void OnPurchased(Wallet wallet)
    {
        PurchasedCount++;
    }
}