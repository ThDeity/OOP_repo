using UnityEngine;

public enum ShopItemKind { Weapon, Consumable, Upgrade }

[CreateAssetMenu(menuName = "Shop/ShopItemConfig", fileName = "ShopItemConfig")]
public sealed class ShopItemConfig : ScriptableObject
{
    [Header("Идентификация")]
    public string Id;
    public ShopItemKind Kind;
    public string DisplayName;
    public int Amount = 1;

    [Header("Цена")]
    public int BasePrice;
    public CurrencyType Currency;

    [Header("Редкость")]
    public Rarity Rarity;

    [Header("Параметры разновидности")]
    public int Damage;       // для Weapon
    public string Effect;    // для Consumable
    public string Target;    // для Upgrade

    [Header("Лимит покупок (0 = без лимита)")]
    public int MaxPurchases;
}