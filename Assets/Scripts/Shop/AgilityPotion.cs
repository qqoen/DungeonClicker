using UnityEngine;

[CreateAssetMenu(fileName = "AgilityPotion", menuName = "Scriptable Objects/Shop/AgilityPotion")]
public class AgilityPotion : ShopItemData
{
    public override void Apply(Player player)
    {
        player.BuyAgility(_price);
    }
}
