using TMPro;
using UnityEngine;

public class StatsView : MonoBehaviour
{
    [SerializeField] private TMP_Text _strengthText;
    [SerializeField] private TMP_Text _agilityText;
    [SerializeField] private TMP_Text _enduranceText;

    public void UpdateTexts(Player player)
    {
        _strengthText.text = $"Strength: {player.Strength}";
        _agilityText.text = $"Agility: {player.Agility}";
        _enduranceText.text = $"Endurance: {player.Endurance}";
    }
}
