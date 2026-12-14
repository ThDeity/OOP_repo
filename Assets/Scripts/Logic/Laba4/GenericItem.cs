using UnityEngine;

public sealed class GenericItem : ShopItem
{
    public string Effect { get; }
    public Sprite Icon { get; }

    public GenericItem(string name, int amount, Price basePrice, Rarity rarity,
                       string effect, Sprite icon,
                       IPriceModifier priceRule = null,
                       IAvailabilityLimit availability = null)
        : base(name, amount, basePrice, rarity, priceRule, availability)
    {
        Effect = effect;
        Icon = icon;
    }

    protected override void OnPurchased(Wallet wallet) { }
}