using Common;
using System;
using UnityEngine;
using UnityEngine.UI;

public class LocationsListView : MonoBehaviour
{
    [SerializeField] private LocationItemView _prefab;
    [SerializeField] private ScrollRect _scroll;
    [SerializeField] private LocationsDatabase _locationsDb;
    [SerializeField] private Player _player;
    [SerializeField] private Dungeon _dungeon;

    public void Initialize(Action onClick)
    {
        _scroll.content.transform.DestroyChildren();

        foreach (var item in _locationsDb.Locations)
        {
            var locationItem = Instantiate(_prefab, _scroll.content);
            locationItem.Initialize(item, () =>
            {
                if (_player.HasBoughtLocation(item.Id))
                {
                    _dungeon.SelectLocation(item.Id);
                    SelectItem(item.Id);
                }
                else
                {
                    if (_player.TryBuyLocation(item))
                    {
                        locationItem.SetIsBought(true);
                    }
                }

                onClick();
            });
            locationItem.SetIsBought(_player.HasBoughtLocation(item.Id));
            locationItem.SetSelected(_dungeon.CurrentLocationId == item.Id);
        }
    }

    private void SelectItem(string id)
    {
        for (var i = 0; i < _scroll.content.childCount; i++)
        {
            var item = _scroll.content.GetChild(i).GetComponent<LocationItemView>();

            item.SetSelected(item.Id == id);
        }
    }
}
