using System;
using UnityEngine;

public sealed class ItemBuilder
{
    private string _name;
    private Price? _price;
    private Rarity? _rarity;
    private string _effect;
    private Sprite _icon;

    public ItemBuilder WithName(string name) { _name = name; return this; }
    public ItemBuilder WithPrice(Price price) { _price = price; return this; }
    public ItemBuilder WithRarity(Rarity rarity) { _rarity = rarity; return this; }
    public ItemBuilder WithEffect(string effect) { _effect = effect; return this; }
    public ItemBuilder WithIcon(Sprite icon) { _icon = icon; return this; }

    public GenericItem Build()
    {
        if (string.IsNullOrWhiteSpace(_name))
            throw new InvalidOperationException("Нельзя собрать предмет без имени");
        if (!_price.HasValue)
            throw new InvalidOperationException("Нельзя собрать предмет без цены");
        if (!_rarity.HasValue)
            throw new InvalidOperationException("Нельзя собрать предмет без редкости");
        if (string.IsNullOrWhiteSpace(_effect))
            throw new InvalidOperationException("Нельзя собрать предмет без эффекта");
        if (_icon == null)
            throw new InvalidOperationException("Нельзя собрать предмет без иконки");

        return new GenericItem(_name, 1, _price.Value, _rarity.Value, _effect, _icon);
    }
}