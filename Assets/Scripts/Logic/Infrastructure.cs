using System;
using System.Collections.Generic;

public sealed class InMemoryShopStorage : IShopStorage
{
    private readonly List<ShopItem> _items = new List<ShopItem>();

    public void Add(ShopItem item)
    {
        if (item == null) throw new ArgumentNullException(nameof(item));
        _items.Add(item);
    }

    public ShopItem Find(string name)
    {
        foreach (var i in _items)
            if (i.Name == name) return i;
        return null;
    }

    public IReadOnlyList<ShopItem> GetAll() => _items;
    public int Count => _items.Count;
}

public sealed class SystemTimeProvider : ITimeProvider
{
    public DateTime UtcNow => DateTime.UtcNow;
}

public sealed class SystemRandomProvider : IRandomProvider
{
    private readonly Random _random = new Random();
    public int Next(int minInclusive, int maxExclusive) => _random.Next(minInclusive, maxExclusive);
}