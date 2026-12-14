using System;
using NUnit.Framework;
using UnityEngine;

public class ItemBuilderTests
{
    private Sprite _icon;
    [SetUp]
    public void Setup() => _icon = Sprite.Create(
        new Texture2D(1, 1), new Rect(0, 0, 1, 1), new Vector2(0.5f, 0.5f));

    [Test]
    public void Build_ValidItem_Ok()
    {
        var item = new ItemBuilder()
            .WithName("Çוכüו").WithPrice(new Price(10, CurrencyType.Coins))
            .WithRarity(Rarity.Common).WithEffect("Heal").WithIcon(_icon)
            .Build();
        Assert.AreEqual("Çוכüו", item.Name);
        Assert.AreEqual(10, item.BasePrice.Amount);
    }

    [Test]
    public void Build_WithoutPrice_Throws()
    {
        Assert.Throws<InvalidOperationException>(() =>
            new ItemBuilder()
                .WithName("Ìוק").WithRarity(Rarity.Common)
                .WithEffect("dmg").WithIcon(_icon).Build());
    }

    [Test]
    public void Build_WithoutIcon_Throws()
    {
        Assert.Throws<InvalidOperationException>(() =>
            new ItemBuilder()
                .WithName("Ìוק").WithPrice(new Price(10, CurrencyType.Coins))
                .WithRarity(Rarity.Common).WithEffect("dmg").Build());
    }
}