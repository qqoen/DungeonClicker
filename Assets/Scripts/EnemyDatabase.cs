using System;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "EnemyDatabase", menuName = "Scriptable Objects/EnemyDatabase")]
public class EnemyDatabase : ScriptableObject
{
    [SerializeField] private List<EnemyData> _enemies;
    public IEnumerable<EnemyData> Enemies => _enemies;

    [Serializable]
    public class EnemyData
    {
        [SerializeField] private string _name;
        [SerializeField] private int _maxHp;
        [SerializeField] private Sprite _sprite;
        [SerializeField] private int _baseReward;
        [SerializeField] private string _locationId;

        public string Name => _name;
        public int MaxHp => _maxHp;
        public Sprite Sprite => _sprite;
        public int BaseReward => _baseReward;
        public string LocationId => _locationId;
    }
}
