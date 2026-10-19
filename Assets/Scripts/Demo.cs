using System;
using UnityEngine;

public class Demo : MonoBehaviour
{
    private void Start()
    {
        Debug.Log("===== ЗАДАНИЕ 4: демонстрация защиты =====");

        Wallet wallet = new Wallet(100, 300, false);
        Wallet second = new Wallet(50);

        Shop shop = new Shop(new PercentDiscountPriceModifier(10));

        Weapon sword = new Weapon(
            "Меч",
            2,
            new Price(30, CurrencyType.Coins),
            Rarity.Common,
            10,
            new NoPriceModifier(),
            new LimitedAvailability(1));

        Consumable potion = new Consumable(
            "Зелье",
            5,
            new Price(10, CurrencyType.Coins),
            Rarity.Common,
            "Heal");

        Upgrade shieldUpgrade = new Upgrade(
            "Улучшение щита",
            1,
            new Price(50, CurrencyType.Coins),
            Rarity.Rare,
            "Shield",
            new RarityMarkupPriceModifier());

        Weapon premiumSword = new Weapon(
            "Премиум-меч",
            1,
            new Price(100, CurrencyType.Premium),
            Rarity.Epic,
            50,
            new RarityMarkupPriceModifier());

        shop.AddItem(sword);
        shop.AddItem(potion);
        shop.AddItem(shieldUpgrade);
        shop.AddItem(premiumSword);

        Debug.Log($"Кошельков создано: {Wallet.WalletsCount}");
        Debug.Log($"START_COINS = {Wallet.START_COINS}");
        Debug.Log($"Стоимость витрины (Coins): {shop.GetFullPrice(CurrencyType.Coins)}");
        Debug.Log($"Стоимость витрины (Premium): {shop.GetFullPrice(CurrencyType.Premium)}");

        Debug.Log("--- Корректные операции ---");

        wallet.Add(50);
        Debug.Log($"После +50: {wallet}");

        if (shop.BuyItem("Меч", wallet))
            Debug.Log($"Куплен меч. {wallet}, {sword}");

        if (shop.BuyItem("Зелье", wallet))
            Debug.Log($"Куплено зелье. {wallet}, {potion}");

        wallet.Add(new Price(200, CurrencyType.Premium));
        if (shop.BuyItem("Премиум-меч", wallet))
            Debug.Log($"Куплен премиум-меч. {wallet}, {premiumSword}");

        Debug.Log("Что могу себе позволить:");
        foreach (ShopItem it in shop.WhatCanIBuy(wallet))
            Debug.Log($"  -> {it}");

        Debug.Log("--- Некорректные попытки ---");

        Try("Потратить больше, чем есть",
            () => wallet.Spend(9999), wallet);

        Try("Начислить -50 монет",
            () => wallet.Add(-50), wallet);

        Try("Купить товар, которого нет на витрине",
            () =>
            {
                if (!shop.BuyItem("Арбалет", wallet))
                    throw new InvalidOperationException("Товара нет на витрине");
            },
            wallet);

        Try("Купить меч второй раз при лимите 1",
            () =>
            {
                if (!shop.BuyItem("Меч", wallet))
                    throw new InvalidOperationException("Лимит доступности исчерпан");
            },
            wallet);

        wallet.ChangeStatus(true);

        Try("Потратить из заблокированного кошелька",
            () => wallet.Spend(10), wallet);

        wallet.ChangeStatus(false);

        Debug.Log("===== Демонстрация завершена =====");
    }

    private void Try(string label, Action action, Wallet wallet)
    {
        string before = wallet.ToString();

        try
        {
            action();
            Debug.LogWarning($"[ДЕМО] '{label}' не должно было пройти, но прошло");
        }
        catch (Exception e)
        {
            Debug.Log($"Отбито: '{label}' -> {e.Message}. Состояние: {wallet} (было {before})");
        }
    }
}