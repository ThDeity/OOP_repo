using UnityEngine;
using UnityEngine.UI;

public sealed class CoinsLabel : MonoBehaviour
{
    [SerializeField] private Text _text;
    private Wallet _wallet;

    public void Init(Wallet wallet) => _wallet = wallet;

    private void Update()
    {
        if (_wallet == null || _text == null) return;
        _text.text = $"Монеты: {_wallet.Balance}";
    }
}