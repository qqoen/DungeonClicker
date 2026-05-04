using UnityEngine;

public class Enemy
{
    private readonly EnemyDatabase.EnemyData _data;

    private int _hp;
    public int Hp => _hp;

    public Sprite Sprite => _data.Sprite;
    public int MaxHp => _data.MaxHp;
    public string Name => _data.Name;

    public Enemy(EnemyDatabase.EnemyData data)
    {
        _data = data;
        _hp = data.MaxHp;
    }

    public void Hit(int dmg)
    {
        _hp = Mathf.Max(0, _hp - dmg);
    }

    public int GetReward()
    {
        var goldReward = (int) (_data.BaseReward * Random.Range(0.9f, 1.1f));
        return goldReward;
    }
}
