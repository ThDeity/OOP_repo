using System;
using System.Collections.Generic;
using UnityEngine;

public interface IShopCatalog
{
    IReadOnlyList<CatalogEntry> GetEntries();
}

public sealed class CatalogEntry
{
    public ShopItem Item { get; }
    public string IconKey { get; }
    public string Description { get; }

    public CatalogEntry(ShopItem item, string iconKey, string description)
    {
        Item = item;
        IconKey = iconKey;
        Description = description;
    }
}

[Serializable]
public sealed class ForeignCatalogDto
{
    public ForeignItemDto[] items;
}

[Serializable]
public sealed class ForeignItemDto
{
    public string item_name;
    public string cost;
    public int stock;
    public string kind;
    public string rarity;
    public string payload;
}

public sealed class JsonShopCatalogAdapter : IShopCatalog
{
    private readonly TextAsset _source;
    private readonly List<CatalogEntry> _entries = new List<CatalogEntry>();

    public JsonShopCatalogAdapter(TextAsset source)
    {
        _source = source;
        Parse();
    }

    public IReadOnlyList<CatalogEntry> GetEntries() => _entries;

    private void Parse()
    {
        if (_source == null)
            return;

        var dto = JsonUtility.FromJson<ForeignCatalogDto>(_source.text);
        if (dto == null || dto.items == null)
            return;

        foreach (var f in dto.items)
        {
            if (string.IsNullOrWhiteSpace(f.item_name))
                continue;

            if (!PriceStringParser.TryParse(f.cost, out Price price))
                continue;

            Rarity rarity = ParseRarity(f.rarity);
            int stock = f.stock > 0 ? f.stock : 1;
            string kind = (f.kind ?? string.Empty).ToLowerInvariant();

            ShopItem item;
            switch (kind)
            {
                case "weapon":
                    item = new Weapon(
                        f.item_name,
                        stock,
                        price,
                        rarity,
                        ParseInt(f.payload));
                    break;

                case "upgrade":
                    item = new Upgrade(
                        f.item_name,
                        stock,
                        price,
                        rarity,
                        string.IsNullOrWhiteSpace(f.payload) ? "unknown" : f.payload);
                    break;

                default:
                    item = new Consumable(
                        f.item_name,
                        stock,
                        price,
                        rarity,
                        string.IsNullOrWhiteSpace(f.payload) ? "unknown" : f.payload);
                    break;
            }

            _entries.Add(new CatalogEntry(
                item,
                f.item_name,
                f.payload ?? string.Empty));
        }
    }

    private static Rarity ParseRarity(string value)
    {
        if (Enum.TryParse(value, true, out Rarity rarity))
            return rarity;

        return Rarity.Common;
    }

    private static int ParseInt(string value)
    {
        return int.TryParse(value, out int result) ? result : 0;
    }
}

public static class PriceStringParser
{
    public static bool TryParse(string text, out Price price)
    {
        price = default;

        if (string.IsNullOrWhiteSpace(text))
            return false;

        long amount = 0;
        bool hasDigit = false;
        string letters = string.Empty;

        foreach (char c in text)
        {
            if (char.IsDigit(c))
            {
                hasDigit = true;
                amount = amount * 10 + (c - '0');

                if (amount > int.MaxValue)
                    return false;
            }
            else if (char.IsLetter(c))
            {
                letters += char.ToLowerInvariant(c);
            }
        }

        if (!hasDigit)
            return false;

        CurrencyType currency = letters.Contains("premium")
            ? CurrencyType.Premium
            : CurrencyType.Coins;

        price = new Price((int)amount, currency);
        return true;
    }
}