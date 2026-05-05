using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public class LocationItemView : MonoBehaviour
{
    [SerializeField] private TMP_Text _name;
    [SerializeField] private TMP_Text _cost;
    [SerializeField] private Button _button;
    [SerializeField] private Image _panel;

    private string _id;
    public string Id => _id;

    public void Initialize(LocationsDatabase.LocationData data, UnityAction onClick)
    {
        _id = data.Id;
        _name.text = data.Name;
        _cost.text = $"{data.Price}g";
        _button.onClick.AddListener(onClick);
    }

    public void SetIsBought(bool isBought)
    {
        _cost.gameObject.SetActive(!isBought);
    }

    public void SetSelected(bool isSelected)
    {
        _panel.color = isSelected ? new Color(0, 1, 0, 0.75f) : new Color(0, 0, 0, 0.75f);
    }
}
