public interface IAvailabilityLimit
{
    bool CanPurchase { get; }
    void RegisterPurchase();
}

public sealed class UnlimitedAvailability : IAvailabilityLimit
{
    public bool CanPurchase => true;
    public void RegisterPurchase() { }
}

public sealed class LimitedAvailability : IAvailabilityLimit
{
    private int _remaining;

    public LimitedAvailability(int maxPurchases)
    {
        if (maxPurchases < 0)
            throw new System.ArgumentOutOfRangeException(nameof(maxPurchases));

        _remaining = maxPurchases;
    }

    public bool CanPurchase => _remaining > 0;

    public void RegisterPurchase()
    {
        if (_remaining <= 0)
            throw new System.InvalidOperationException("Лимит доступности исчерпан");

        _remaining--;
    }
}