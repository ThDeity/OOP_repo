using System;

public abstract class ShopItem
{
    private readonly string _name;
    private readonly Price _basePrice;
    private int _amount;
    private readonly IPriceModifier _priceRule;
    private readonly IAvailabilityLimit _availability;

    public string Name => _name;
    public int Amount => _amount;
    public Price BasePrice => _basePrice;
    public Rarity Rarity { get; }
    public IPriceModifier PriceRule => _priceRule;
    public IAvailabilityLimit Availability => _availability;

    protected ShopItem(
        string name,
        int amount,
        Price basePrice,
        Rarity rarity,
        IPriceModifier priceRule = null,
        IAvailabilityLimit availability = null)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Name can't be blank", nameof(name));
        if (amount < 0)
            throw new ArgumentOutOfRangeException(nameof(amount));

        _name = name;
        _amount = amount;
        _basePrice = basePrice;
        Rarity = rarity;
        _priceRule = priceRule ?? new NoPriceModifier();
        _availability = availability ?? new UnlimitedAvailability();
    }

    public bool CanBuy(Wallet wallet, Price finalPrice)
    {
        if (wallet == null)
            throw new ArgumentNullException(nameof(wallet));

        return _amount > 0
               && _availability.CanPurchase
               && wallet.CanSpend(finalPrice);
    }

    public bool TryPurchase(Wallet wallet, Price finalPrice)
    {
        if (!CanBuy(wallet, finalPrice))
            return false;

        wallet.Spend(finalPrice);
        _amount--;
        _availability.RegisterPurchase();
        OnPurchased(wallet);

        return true;
    }

    public void ChangeAmount(int value)
    {
        if (_amount + value < 0)
            throw new ArgumentOutOfRangeException(nameof(_amount));

        _amount += value;
    }

    protected abstract void OnPurchased(Wallet wallet);

    public override string ToString() =>
        $"{_name} (base price: {_basePrice}, amount: {_amount}, rarity: {Rarity})";
}