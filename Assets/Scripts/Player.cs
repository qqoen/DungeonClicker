using UnityEngine;

public class Player : MonoBehaviour
{
    [SerializeField] private int _strength = 5;
    public int Strength => _strength;

    private int _playerGold = 0;
    public int Gold => _playerGold;

    public void AddGold(int amount)
    {
        _playerGold += amount;
    }

    public int GetDamage()
    {
        int dmg = (int)Mathf.Round(_strength * Random.Range(0.8f, 1.2f));
        return dmg;
    }
}
