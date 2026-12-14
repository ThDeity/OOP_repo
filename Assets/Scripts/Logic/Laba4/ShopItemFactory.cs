using System;
using System.Collections.Generic;

public sealed class ShopItemFactory : IShopItemFactory
{
    private readonly Dictionary<string, ShopItemConfig> _registry =
        new Dictionary<string, ShopItemConfig>();
    private readonly Shop _shop;

    public ShopItemFactory(Shop shop)
    {
        _shop = shop ?? throw new ArgumentNullException(nameof(shop));
    }

    public void Register(ShopItemConfig config)
    {
        if (config == null) throw new ArgumentNullException(nameof(config));
        if (string.IsNullOrWhiteSpace(config.Id))
            throw new ArgumentException("Config.Id не задан", nameof(config));

        _registry[config.Id] = config;
    }

    public ShopItem Create(string id)
    {
        if (string.IsNullOrWhiteSpace(id))
            throw new ArgumentException("id не задан", nameof(id));
        if (!_registry.TryGetValue(id, out var cfg))
            throw new ArgumentException($"Неизвестный идентификатор товара: '{id}'", nameof(id));

        var price = new Price(cfg.BasePrice, cfg.Currency);
        IAvailabilityLimit availability = cfg.MaxPurchases > 0
            ? (IAvailabilityLimit)new LimitedAvailability(cfg.MaxPurchases)
            : new UnlimitedAvailability();

        ShopItem item = cfg.Kind switch
        {
            ShopItemKind.Weapon => new Weapon(cfg.DisplayName, cfg.Amount, price, cfg.Rarity, cfg.Damage, null, availability),
            ShopItemKind.Consumable => new Consumable(cfg.DisplayName, cfg.Amount, price, cfg.Rarity, cfg.Effect, null, availability),
            ShopItemKind.Upgrade => new Upgrade(cfg.DisplayName, cfg.Amount, price, cfg.Rarity, cfg.Target, null, availability),
            _ => throw new ArgumentException($"Неподдерживаемый Kind: {cfg.Kind}")
        };

        _shop.AddItem(item);
        return item;
    }
}