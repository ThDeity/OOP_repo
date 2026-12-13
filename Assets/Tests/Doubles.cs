using System;
using System.Collections.Generic;

public sealed class FakeTimeProvider : ITimeProvider
{
    public DateTime UtcNow { get; set; }
}

public sealed class FakeRandomProvider : IRandomProvider
{
    private readonly Queue<int> _values;
    public FakeRandomProvider(params int[] values) => _values = new Queue<int>(values);
    public int Next(int minInclusive, int maxExclusive)
    {
        if (_values.Count == 0)
            throw new InvalidOperationException("No predefined random values left");
        return _values.Dequeue();
    }
}

public sealed class FakeShopStorage : IShopStorage
{
    private readonly List<ShopItem> _items = new List<ShopItem>();
    public int AddCalls { get; private set; }
    public int FindCalls { get; private set; }

    public void Add(ShopItem item) { AddCalls++; _items.Add(item); }

    public ShopItem Find(string name)
    {
        FindCalls++;
        foreach (var i in _items) if (i.Name == name) return i;
        return null;
    }

    public IReadOnlyList<ShopItem> GetAll() => _items;
    public int Count => _items.Count;
}