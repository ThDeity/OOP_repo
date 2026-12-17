using System.Collections.Generic;
using UnityEngine;

public interface IIconSource
{
    Sprite Get();
}

public interface IResourceLoader<T>
{
    T Load(string key);
}

public sealed class ResourceCache
{
    public static ResourceCache Instance { get; } = new ResourceCache(8);

    private readonly Dictionary<string, Sprite> _map = new Dictionary<string, Sprite>();
    private readonly LinkedList<string> _lru = new LinkedList<string>();
    private readonly int _maxEntries;

    public int LoadCount { get; private set; }
    public int Count => _map.Count;

    private ResourceCache(int maxEntries)
    {
        _maxEntries = maxEntries;
    }

    public Sprite GetOrLoad(string key, IResourceLoader<Sprite> loader)
    {
        if (_map.TryGetValue(key, out Sprite cached))
        {
            Touch(key);
            return cached;
        }

        Sprite loaded = loader.Load(key);
        LoadCount++;
        _map[key] = loaded;
        _lru.AddFirst(key);
        Trim();
        return loaded;
    }

    private void Touch(string key)
    {
        var node = _lru.Find(key);
        if (node == null)
            return;

        _lru.Remove(node);
        _lru.AddFirst(node);
    }

    private void Trim()
    {
        while (_map.Count > _maxEntries)
        {
            var last = _lru.Last;
            if (last == null)
                break;

            _lru.RemoveLast();
            _map.Remove(last.Value);
        }
    }

    public void Clear()
    {
        _map.Clear();
        _lru.Clear();
        LoadCount = 0;
    }
}

public sealed class SpriteResourceLoader : IResourceLoader<Sprite>
{
    public Sprite Load(string key)
    {
        Sprite sprite = Resources.Load<Sprite>(key);
        if (sprite != null)
            return sprite;

        return CreatePlaceholder(key);
    }

    private static Sprite CreatePlaceholder(string key)
    {
        var texture = new Texture2D(1, 1);
        int hash = key != null ? key.GetHashCode() : 0;
        float r = Mathf.Abs(hash % 255) / 255f;
        float g = Mathf.Abs((hash / 255) % 255) / 255f;
        float b = Mathf.Abs((hash / 65025) % 255) / 255f;

        texture.SetPixel(0, 0, new Color(r, g, b, 1f));
        texture.Apply();

        return Sprite.Create(
            texture,
            new Rect(0, 0, 1, 1),
            new Vector2(0.5f, 0.5f));
    }
}

public sealed class LazySpriteProxy : IIconSource
{
    private readonly string _key;
    private readonly ResourceCache _cache;
    private readonly IResourceLoader<Sprite> _loader;
    private Sprite _loaded;

    public LazySpriteProxy(
        string key,
        ResourceCache cache,
        IResourceLoader<Sprite> loader)
    {
        _key = key;
        _cache = cache;
        _loader = loader;
    }

    public Sprite Get()
    {
        if (_loaded == null)
            _loaded = _cache.GetOrLoad(_key, _loader);

        return _loaded;
    }
}