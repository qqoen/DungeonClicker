using UnityEngine;

[CreateAssetMenu(fileName = "StrengthPotion", menuName = "Scriptable Objects/Shop/StrengthPotion")]
public class StrengthPotion : ShopItemData
{
    public override void Apply(Player player)
    {
        player.BuyStrength(_price);
    }
}
