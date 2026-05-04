using TMPro;
using UnityEngine;

public class StatsView : MonoBehaviour
{
    [SerializeField] private TMP_Text _strengthText;

    public void UpdateTexts(Player player)
    {
        _strengthText.text = $"Strength: {player.Strength}";
    }
}
