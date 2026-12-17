using System;
using System.Collections.Generic;

public interface IShowcaseNode
{
    string Title { get; }
    Price TotalPrice { get; }
    int TotalCount { get; }
    void Add(IShowcaseNode child);
}

public interface IPriceProvider
{
    Price GetFinalPrice(ShopItem item);
}

public sealed class ShopPriceProvider : IPriceProvider
{
    private readonly Shop _shop;

    public ShopPriceProvider(Shop shop)
    {
        _shop = shop;
    }

    public Price GetFinalPrice(ShopItem item) => _shop.GetFinalPrice(item);
}

public sealed class ShowcaseProduct : IShowcaseNode
{
    private readonly ShopItem _item;
    private readonly int _quantity;
    private readonly IPriceProvider _priceProvider;

    public string Title { get; }

    public ShowcaseProduct(
        string title,
        ShopItem item,
        int quantity,
        IPriceProvider priceProvider)
    {
        Title = title;
        _item = item;
        _quantity = quantity;
        _priceProvider = priceProvider;
    }

    public Price TotalPrice
    {
        get
        {
            Price price = _priceProvider.GetFinalPrice(_item);
            return price.WithAmount(price.Amount * _quantity);
        }
    }

    public int TotalCount => _quantity;

    public void Add(IShowcaseNode child)
    {
        throw new NotSupportedException("Товар не может содержать дочерние узлы");
    }
}

public sealed class ShowcaseSection : IShowcaseNode
{
    private readonly List<IShowcaseNode> _children = new List<IShowcaseNode>();

    public string Title { get; }

    public ShowcaseSection(string title)
    {
        Title = title;
    }

    public void Add(IShowcaseNode child)
    {
        if (child == null)
            throw new ArgumentNullException(nameof(child));

        if (ReferenceEquals(child, this))
            throw new InvalidOperationException("Нельзя поместить раздел внутрь самого себя");

        _children.Add(child);
    }

    public Price TotalPrice
    {
        get
        {
            Price sum = new Price(0, CurrencyType.Coins);
            bool first = true;

            foreach (var child in _children)
            {
                Price childPrice = child.TotalPrice;

                if (first)
                {
                    sum = childPrice;
                    first = false;
                }
                else
                {
                    if (childPrice.Currency != sum.Currency)
                        throw new InvalidOperationException("Нельзя суммировать разные валюты");

                    sum = sum.WithAmount(sum.Amount + childPrice.Amount);
                }
            }

            return sum;
        }
    }

    public int TotalCount
    {
        get
        {
            int sum = 0;
            foreach (var child in _children)
                sum += child.TotalCount;
            return sum;
        }
    }
}