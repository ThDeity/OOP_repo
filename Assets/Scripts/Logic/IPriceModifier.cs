public interface IPriceModifier
{
    Price Apply(ShopItem item, Price basePrice);
}