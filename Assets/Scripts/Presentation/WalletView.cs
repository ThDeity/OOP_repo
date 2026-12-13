using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class WalletView : MonoBehaviour
{
    [SerializeField] private int _startBalance;
    [SerializeField] private int _maxBalance;

    private Wallet _wallet;
    private PlayerActions _actions;

    public int Coins => _wallet.Balance;

    private void Awake()
    {
        _actions = new PlayerActions();
    }

    private void OnEnable()
    {
        _actions.WalletActionsMap.Enable();

        _actions.WalletActionsMap.SpendMoney.performed += OnSpend;
        _actions.WalletActionsMap.AddMoney.performed += OnAdd;
    }

    private void OnDisable()
    {
        _actions.WalletActionsMap.SpendMoney.performed -= OnSpend;
        _actions.WalletActionsMap.AddMoney.performed -= OnAdd;

        _actions.WalletActionsMap.Disable();
    }

    private void OnAdd(InputAction.CallbackContext ctx) => Add();
    private void OnSpend(InputAction.CallbackContext ctx) => Spend();

    private void Start()
    {
        _wallet = new Wallet(_startBalance, _maxBalance);
    }

    private void Add()
    {
        try { _wallet.Add(1); }
        catch (Exception e) { Debug.Log(e.Message); }

        Debug.Log(_wallet);
    }

    private void Spend()
    {
        try { _wallet.Spend(1); }
        catch (Exception e) { Debug.Log(e.Message); }

        Debug.Log(_wallet);
    }
}