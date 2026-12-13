using System;

public class Item
{
    private readonly string _name;
    private readonly int _price;
    private int _amount;

    public string Name => _name;
    public int Amount => _amount;
    public int Price => _price;

    public Item(string name, int amount, int price)
    {
        if (amount < 0)
            throw new ArgumentOutOfRangeException(nameof(amount));
        if (price < 0)
            throw new ArgumentOutOfRangeException(nameof(price));
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Name can't be blank", nameof(name));

        _name = name;
        _amount = amount;
        _price = price;
    }

    public void ChangeAmount(int value)
    {
        if (_amount + value < 0)
            throw new ArgumentOutOfRangeException(nameof(_amount));

        _amount += value;
    }

    public override string ToString() => $"{_name} (price: {_price}, amount: {_amount})";
}