using UnityEngine;
using UnityEngine.UI;

public sealed class PurchaseFacadeScene : MonoBehaviour
{
    public Text output;
    public Button buyButton;
    public Button failGrantButton;
    public Button directButton;

    private Wallet _wallet;
    private Shop _shop;
    private PurchaseService _purchaseService;

    private void Start()
    {
        _wallet = new Wallet(1000, 5000);
        _shop = new Shop();

        _shop.AddItem(new Consumable(
            "Health Potion",
            5,
            new Price(120, CurrencyType.Coins),
            Rarity.Common,
            "Heal 50"));

        _shop.AddItem(new Consumable(
            "Cursed Relic",
            1,
            new Price(300, CurrencyType.Coins),
            Rarity.Epic,
            "Curse"));

        var grant = new GrantService { FailOnName = "Cursed Relic" };
        var workflow = new PurchaseWorkflow(_shop, grant);

        _purchaseService = new PurchaseService(
            workflow,
            new DebugAudioService(),
            new TextShopView(output));

        buyButton.onClick.AddListener(() =>
            _purchaseService.Purchase("Health Potion", _wallet));

        failGrantButton.onClick.AddListener(() =>
            _purchaseService.Purchase("Cursed Relic", _wallet));

        directButton.onClick.AddListener(DirectBuy);

        output.text = $"Wallet: {_wallet.Balance} coins";
    }

    private void DirectBuy()
    {
        bool ok = _shop.BuyItem("Health Potion", _wallet);
        output.text =
            $"Direct access, bypass facade\n" +
            $"ok={ok}, coins={_wallet.Balance}";
    }
}