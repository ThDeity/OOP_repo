public sealed class IdleState : ITraderState
{
    public string Name => "Ожидание";
    public bool CanBuy => false;

    public ITraderState Handle(Trader trader, TraderEvent evt)
    {
        switch (evt)
        {
            case TraderEvent.OpenBargaining:
                return new BargainingState();
            case TraderEvent.StartBreak:
                return new ClosedForBreakState(3f);
            default:
                return null;
        }
    }

    public ITraderState Tick(Trader trader, float dt) => this;
}

public sealed class BargainingState : ITraderState
{
    public string Name => "Торг";
    public bool CanBuy => true;

    public ITraderState Handle(Trader trader, TraderEvent evt)
    {
        switch (evt)
        {
            case TraderEvent.StartExchange:
                return new ExchangeState();
            case TraderEvent.CloseShop:
                return new IdleState();
            case TraderEvent.StartBreak:
                return new ClosedForBreakState(3f);
            default:
                return null;
        }
    }

    public ITraderState Tick(Trader trader, float dt) => this;
}

public sealed class ExchangeState : ITraderState
{
    public string Name => "Обмен";
    public bool CanBuy => false;

    public ITraderState Handle(Trader trader, TraderEvent evt)
    {
        switch (evt)
        {
            case TraderEvent.FinishExchange:
                return new BargainingState();
            case TraderEvent.CloseShop:
                return new IdleState();
            default:
                return null;
        }
    }

    public ITraderState Tick(Trader trader, float dt) => this;
}

public sealed class ClosedForBreakState : ITraderState
{
    private float _remaining;

    public ClosedForBreakState(float seconds = 3f)
    {
        _remaining = seconds;
    }

    public string Name => "Закрыт на перерыв";
    public bool CanBuy => false;

    public ITraderState Handle(Trader trader, TraderEvent evt)
    {
        if (evt == TraderEvent.EndBreak)
            return new IdleState();

        return null;
    }

    public ITraderState Tick(Trader trader, float dt)
    {
        _remaining -= dt;
        if (_remaining <= 0f)
            return new IdleState();

        return this;
    }
}