using UnityEngine;
using UnityEngine.UI;

public sealed class PriceDecoratorScene : MonoBehaviour
{
    public Text output;

    private void Start()
    {
        var item = new Weapon(
            "Epic Rifle",
            1,
            new Price(1000, CurrencyType.Coins),
            Rarity.Epic,
            35);

        IPriceModifier rarity =
            new RarityMarkupDecorator(new NoPriceModifier());

        IPriceModifier coupon =
            new CouponDecorator(new NoPriceModifier(), 30);

        IPriceModifier seasonal =
            new SeasonalDiscountDecorator(new NoPriceModifier(), 20);

        IPriceModifier chosenOrder =
            new SeasonalDiscountDecorator(
                new CouponDecorator(
                    new RarityMarkupDecorator(new NoPriceModifier()),
                    30),
                20);

        IPriceModifier reverseOrder =
            new CouponDecorator(
                new SeasonalDiscountDecorator(
                    new RarityMarkupDecorator(new NoPriceModifier()),
                    20),
                30);

        output.text =
            $"Base: {GetPrice(item, new NoPriceModifier())}\n" +
            $"Rarity only: {GetPrice(item, rarity)}\n" +
            $"Coupon only: {GetPrice(item, coupon)}\n" +
            $"Seasonal only: {GetPrice(item, seasonal)}\n" +
            $"Chosen order: {GetPrice(item, chosenOrder)}\n" +
            $"Reverse order: {GetPrice(item, reverseOrder)}\n" +
            $"All together: {GetPrice(item, chosenOrder)}";
    }

    private static Price GetPrice(ShopItem item, IPriceModifier modifier)
    {
        var shop = new Shop(priceModifier: modifier);
        return shop.GetFinalPrice(item);
    }
}