using System;
using System.Collections.Generic;
using UnityEngine;

public sealed class CoinPool
{
    private readonly Coin _prefab;
    private readonly Transform _parent;
    private readonly Stack<Coin> _free = new Stack<Coin>();
    private readonly List<Coin> _all = new List<Coin>();

    public CoinPool(Coin prefab, int prewarm, Transform parent)
    {
        _prefab = prefab ?? throw new ArgumentNullException(nameof(prefab));
        _parent = parent;
        for (int i = 0; i < prewarm; i++)
        {
            var c = UnityEngine.Object.Instantiate(_prefab, _parent);
            c.gameObject.SetActive(false);
            _free.Push(c);
            _all.Add(c);
        }
    }

    public int CountFree => _free.Count;
    public int CountAll => _all.Count;
    public int CountActive => CountAll - _free.Count;

    public Coin Get()
    {
        Coin c;
        if (_free.Count > 0) c = _free.Pop();
        else
        {
            c = UnityEngine.Object.Instantiate(_prefab, _parent);
            _all.Add(c);
        }
        c.gameObject.SetActive(true);
        return c;
    }

    public void Return(Coin c)
    {
        if (c == null) throw new ArgumentNullException(nameof(c));
        c.ResetState();
        c.gameObject.SetActive(false);
        _free.Push(c);
    }
}