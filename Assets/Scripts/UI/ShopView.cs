using System;
using UnityEngine;
using UnityEngine.UI;

public class ShopView : MonoBehaviour
{
    [SerializeField] private ShopItemView _itemPrefab;
    [SerializeField] private ScrollRect _scroll;
    [SerializeField] private VerticalLayoutGroup _scrollContent;
    [SerializeField] private ShopDatabase _itemsDb;
    [SerializeField] private Player _player;

    public void Initialize(Action onBuy)
    {
        foreach (var item in _itemsDb.Items)
        {
            var itemView = Instantiate(_itemPrefab, _scroll.content);
            itemView.Initialize(item, () =>
            {
                Debug.Log($"buy click: {item.Name}");

                item.Apply(_player);
                onBuy();
            });
        }
    }
}
