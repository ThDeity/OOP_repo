using System;
using UnityEngine;

public class Demo : MonoBehaviour
{
    private void Start()
    {
        Debug.Log("===== «јƒјЌ»≈ 4: демонстраци€ защиты =====");

        // --- создание объектов ---
        Wallet wallet = new Wallet(100, 300, false);   // полный конструктор
        Wallet second = new Wallet(50);                // упрощЄнный (START_COINS)

        Item sword = new Item("ћеч", 30, 2);
        Item potion = new Item("«елье", 10, 5);
        Item shield = new Item("ўит", 50, 1);
        Item bow = new Item("Ћук", 25, 0);        // на витрине, но кончилс€

        Shop shop = new Shop();
        shop.AddItem(sword);
        shop.AddItem(potion);
        shop.AddItem(shield);
        shop.AddItem(bow);

        Debug.Log($" ошельков создано: {Wallet.WalletsCount}");
        Debug.Log($"START_COINS = {Wallet.START_COINS}");
        Debug.Log($"—тоимость витрины: {shop.GetFullPrice()}");

        // --- корректные операции ---
        Debug.Log("---  орректные операции ---");
        wallet.Add(50);
        Debug.Log($"ѕосле +50: {wallet}");

        if (shop.BuyItem("ћеч", wallet))
            Debug.Log($" уплен меч. {wallet}, {sword}");

        if (shop.BuyItem("«елье", wallet))
            Debug.Log($" уплено зелье. {wallet}, {potion}");

        Debug.Log("„то могу себе позволить:");
        foreach (Item it in shop.WhatCanIBuy(wallet.Balance))
            Debug.Log($"  -> {it}");

        // --- некорректные попытки ---
        Debug.Log("--- Ќекорректные попытки ---");

        Try("ѕотратить больше, чем есть",
            () => wallet.Spend(9999), wallet);

        Try("Ќачислить -50 монет",
            () => wallet.Add(-50), wallet);

        Try(" упить товар, которого нет на витрине",
            () => {
                if (!shop.BuyItem("јрбалет", wallet))
                    throw new InvalidOperationException("“овара нет на витрине");
            },
            wallet);

        wallet.ChangeStatus(true);
        Try("ѕотратить из заблокированного кошелька",
            () => wallet.Spend(10), wallet);
        wallet.ChangeStatus(false);

        Debug.Log("===== ƒемонстраци€ завершена =====");
    }

    private void Try(string label, Action action, Wallet wallet)
    {
        string before = wallet.ToString();
        try
        {
            action();
            Debug.LogWarning($"[ƒ≈ћќ] '{label}' не должно было пройти, но прошло");
        }
        catch (Exception e)
        {
            Debug.Log($"ќтбито: '{label}' -> {e.Message}. —осто€ние: {wallet} (было {before})");
        }
    }
}

/*
 —ѕ»—ќ  ѕ–ј¬»Ћ (поле Ч правило Ч где провер€етс€)

 Wallet:
   _maxBalance (readonly) Ч максимум > 0                          Ч Wallet(..) ctor
   _balance               Ч не < 0 при создании                  Ч Wallet(..) ctor
   _balance               Ч не > максимума при создании          Ч Wallet(..) ctor
   _balance               Ч не уходит в минус при трате          Ч Wallet.Spend
   _balance               Ч не превышает максимум при пополнении Ч Wallet.Add
   amount                 Ч сумма любой операции > 0             Ч Wallet.Spend, Wallet.Add
   _isBlocked             Ч при блокировке траты невозможны      Ч Wallet.Spend

 Item:
   _name                  Ч непустое                             Ч Item(..) ctor
   _price                 Ч > 0                                  Ч Item(..) ctor
   _amount                Ч >= 0 при создании                    Ч Item(..) ctor
   _amount                Ч не может стать < 0                   Ч Item.ChangeAmount

 Shop:
   _items                 Ч наружу отдаЄтс€ только копи€         Ч Shop.GetItems
*/