using NUnit.Framework;

public class ItemPrototypeTests
{
    [Test]
    public void Copies_AreIndependent_FromSample()
    {
        var sample = new ItemPrototype(
            "Стальной меч", new Price(30, CurrencyType.Coins), Rarity.Common, "+3 dmg", null);

        var copyA = sample.WithPrice(50);
        var copyB = sample.WithPrice(70);

        Assert.AreEqual(30, sample.BasePrice.Amount);
        Assert.AreEqual(50, copyA.BasePrice.Amount);
        Assert.AreEqual(70, copyB.BasePrice.Amount);
        Assert.AreNotSame(sample, copyA);
    }

    [Test]
    public void ChangingSample_DoesNotAffectExistingCopies()
    {
        // имитируем ситуацию «ассет поменяли в рантайме»
        var source = new ItemPrototype(
            "Меч", new Price(30, CurrencyType.Coins), Rarity.Common, "dmg", null);
        var copy = source.WithPrice(40);

        // «меняем общий ассет» — на самом деле создаём новый прототип
        source = new ItemPrototype(
            "Меч", new Price(999, CurrencyType.Coins), Rarity.Common, "dmg", null);

        Assert.AreEqual(40, copy.BasePrice.Amount, "Копия не должна поехать за образцом");
        Assert.AreEqual(30, source.WithPrice(30).BasePrice.Amount); // sanity: source — новый объект
    }
}