using System.Collections.Generic;
using UnityEngine;

public class Player : MonoBehaviour
{
    [SerializeField] private int _strength = 5;
    public int Strength => _strength;

    [SerializeField] private int _agility = 5;
    public int Agility => _agility;

    [SerializeField] private int _endurance = 1;
    public int Endurance => _endurance;

    [SerializeField] private float _energyRestoreRate = 1.0f;

    private int _gold = 0;
    public int Gold => _gold;

    private int _energy = 0;
    public int Energy => _energy;
    public readonly int MaxEnergy = 100;
    private readonly int _hitEnergyCost = 9;
    public bool CanHit => _energy >= _hitEnergyCost;

    private float _energyRestoreElapsed = 0;

    private readonly HashSet<string> _boughtLocations = new();

    void Awake()
    {
        _energy = MaxEnergy;
    }

    void Update()
    {
        _energyRestoreElapsed += Time.deltaTime;

        if (_energyRestoreElapsed > _energyRestoreRate)
        {
            _energy += _endurance;
            _energyRestoreElapsed = 0;
        }
    }

    public void AddGold(int amount)
    {
        _gold += amount;
    }

    public (int, bool) GetDamage()
    {
        int baseDmg = (int)Mathf.Round(_strength * Random.Range(0.8f, 1.2f));

        int critMult = 2;
        float critChance = _agility / 100.0f;
        bool isCrit = Random.Range(0.0f, 1.0f) < critChance;

        var dmg = isCrit ? baseDmg * critMult : baseDmg;

        //Debug.Log($"Damage: {critChance}, {isCrit}");

        return (dmg, isCrit);
    }

    public void ProcessHit()
    {
        _energy -= _hitEnergyCost;
    }

    public void BuyStrength(int basePrice)
    {
        if (_gold >= basePrice)
        {
            _gold -= basePrice;
            _strength += 1;
        }
    }

    public void BuyAgility(int basePrice)
    {
        if (_gold >= basePrice)
        {
            _gold -= basePrice;
            _agility += 1;
        }
    }

    public void BuyEndurance(int basePrice)
    {
        if (_gold >= basePrice)
        {
            _gold -= basePrice;
            _endurance += 1;
        }
    }

    public bool TryBuyLocation(LocationsDatabase.LocationData data)
    {
        if (_gold >= data.Price && !_boughtLocations.Contains(data.Id))
        {
            _gold -= data.Price;
            _boughtLocations.Add(data.Id);
            return true;
        }
        else
        {
            return false;
        }
    }

    public bool HasBoughtLocation(string id) => _boughtLocations.Contains(id);
}
