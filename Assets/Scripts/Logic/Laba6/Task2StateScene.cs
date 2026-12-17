using UnityEngine;

public sealed class Task2StateScene : MonoBehaviour
{
    private Trader _trader;

    private void Start()
    {
        _trader = new Trader(new Wallet(500, 1000));
    }

    private void Update()
    {
        _trader.Tick(Time.deltaTime);
    }

    private void OnGUI()
    {
        GUILayout.Label("Задание 2. Состояние торговца");
        GUILayout.Label($"Состояние: {_trader.State.Name}");
        GUILayout.Label($"Покупка разрешена: {_trader.CanBuy}");
        GUILayout.Label(_trader.LastMessage);

        foreach (TraderEvent evt in System.Enum.GetValues(typeof(TraderEvent)))
        {
            if (GUILayout.Button(evt.ToString()))
                _trader.TryFire(evt);
        }
    }
}