using UnityEngine;
using System.Collections;

[CreateAssetMenu(fileName = "EndurancePotion", menuName = "Scriptable Objects/Shop/EndurancePotion")]
public class EndurancePotion : ShopItemData
{
    public override void Apply(Player player)
    {
        player.BuyEndurance(_price);
    }
}
