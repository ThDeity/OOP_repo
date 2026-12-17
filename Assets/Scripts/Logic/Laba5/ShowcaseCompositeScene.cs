using System;
using UnityEngine;
using UnityEngine.UI;

public sealed class ShowcaseCompositeScene : MonoBehaviour
{
    public Text output;

    private void Start()
    {
        var shop = new Shop();
        var provider = new ShopPriceProvider(shop);

        var rifle = new ShowcaseProduct(
            "Epic Rifle",
            new Weapon("Epic Rifle", 1, new Price(1000, CurrencyType.Coins), Rarity.Epic, 35),
            1,
            provider);

        var potion = new ShowcaseProduct(
            "Health Potion",
            new Consumable("Health Potion", 5, new Price(120, CurrencyType.Coins), Rarity.Common, "Heal 50"),
            2,
            provider);

        var root = new ShowcaseSection("Витрина");
        var weapons = new ShowcaseSection("Оружие");
        var consumables = new ShowcaseSection("Расходники");
        var bundle = new ShowcaseSection("Набор новичка");

        weapons.Add(rifle);
        consumables.Add(potion);
        bundle.Add(rifle);
        bundle.Add(potion);

        root.Add(weapons);
        root.Add(consumables);
        root.Add(bundle);

        string text =
            $"Root: {root.Title}\n" +
            $"Total price: {root.TotalPrice}\n" +
            $"Total items: {root.TotalCount}\n";

        try
        {
            root.Add(root);
        }
        catch (Exception ex)
        {
            text += $"Self add rejected: {ex.Message}";
        }

        output.text = text;
    }
}