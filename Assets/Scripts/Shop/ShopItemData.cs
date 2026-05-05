using UnityEngine;

public abstract class ShopItemData : ScriptableObject
{
    [SerializeField] protected string _name;
    [SerializeField] protected int _price;
    [SerializeField] protected Sprite _icon;

    public string Name => _name;
    public int Price => _price;
    public Sprite Icon => _icon;

    public abstract void Apply(Player player);
}
