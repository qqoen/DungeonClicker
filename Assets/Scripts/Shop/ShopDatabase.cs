using System;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "ShopDatabase", menuName = "Scriptable Objects/ShopDatabase")]
public class ShopDatabase : ScriptableObject
{
    [SerializeField] private List<ShopItemData> _items;
    public IEnumerable<ShopItemData> Items => _items;
}
