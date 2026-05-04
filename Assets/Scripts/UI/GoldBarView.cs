using TMPro;
using UnityEngine;

public class GoldBarView : MonoBehaviour
{
    [SerializeField] private TMP_Text _text;

    public void UpdateGold(int gold)
    {
        _text.text = gold.ToString();
    }
}
