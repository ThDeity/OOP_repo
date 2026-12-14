using UnityEngine;

public sealed class ItemPrototype
{
    public string Name { get; }
    public Price BasePrice { get; }
    public Rarity Rarity { get; }
    public string Effect { get; }
    public Sprite Icon { get; }

    public ItemPrototype(string name, Price basePrice, Rarity rarity, string effect, Sprite icon)
    {
        Name = name; BasePrice = basePrice; Rarity = rarity; Effect = effect; Icon = icon;
    }

    public ItemPrototype WithPrice(int newAmount) =>
        new ItemPrototype(Name, BasePrice.WithAmount(newAmount), Rarity, Effect, Icon);
}