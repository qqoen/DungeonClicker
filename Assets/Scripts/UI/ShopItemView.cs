using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public class ShopItemView : MonoBehaviour
{
    [SerializeField] private TMP_Text _itemNameText;
    [SerializeField] private TMP_Text _itemPriceText;
    [SerializeField] private Image _icon;
    [SerializeField] private Button _buyButton;

    public void Initialize(ShopItemData itemData, UnityAction onClick)
    {
        _itemNameText.text = itemData.Name;
        _itemPriceText.text = $"{itemData.Price}g";
        _icon.sprite = itemData.Icon;

        _buyButton.onClick.AddListener(onClick);
    }
}
