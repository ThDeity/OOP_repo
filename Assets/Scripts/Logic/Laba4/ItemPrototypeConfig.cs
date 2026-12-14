using UnityEngine;

[CreateAssetMenu(menuName = "Shop/ItemPrototypeConfig", fileName = "ItemPrototypeConfig")]
public sealed class ItemPrototypeConfig : ScriptableObject
{
    [SerializeField] private string _name;
    [SerializeField] private int _basePrice;
    [SerializeField] private CurrencyType _currency;
    [SerializeField] private Rarity _rarity;
    [SerializeField] private string _effect;
    [SerializeField] private Sprite _icon;
    public Sprite Icon => _icon;

    /// <summary>Создаёт неизменяемую копию образца для рантайма.</summary>
    public ItemPrototype CreatePrototype() => new ItemPrototype(
        _name, new Price(_basePrice, _currency), _rarity, _effect, _icon);
}