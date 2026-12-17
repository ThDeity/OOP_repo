using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public sealed class IconProxyScene : MonoBehaviour
{
    public Text output;
    public Button showButton;
    public Button clearButton;

    private readonly string[] _keys =
    {
        "Icons/Potion",
        "Icons/Sword",
        "Icons/Shield"
    };

    private readonly SpriteResourceLoader _loader = new SpriteResourceLoader();

    private void Start()
    {
        showButton.onClick.AddListener(ShowIcons);
        clearButton.onClick.AddListener(() =>
        {
            ResourceCache.Instance.Clear();
            output.text = "Cache cleared";
        });

        output.text = "Нажмите Show Icons. Первый показ загрузит ресурсы, повторный — нет.";
    }

    private void ShowIcons()
    {
        var sprites = new List<Sprite>();

        foreach (string key in _keys)
        {
            var proxy = new LazySpriteProxy(key, ResourceCache.Instance, _loader);
            sprites.Add(proxy.Get());
        }

        output.text =
            $"Cache count: {ResourceCache.Instance.Count}\n" +
            $"Load count: {ResourceCache.Instance.LoadCount}\n" +
            $"Sprites received: {sprites.Count}";
    }

    private void OnDestroy()
    {
        ResourceCache.Instance.Clear();
    }
}