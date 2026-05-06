using UnityEngine;
using System.Linq;
using Common;

public class Dungeon : MonoBehaviour
{
    [SerializeField] private EnemyDatabase _enemyDb;
    [SerializeField] private LocationsDatabase _locationsDb;

    private string _currentLocationId;
    public string CurrentLocationId => _currentLocationId;

    public void Initialize()
    {
        var firstLocation = _locationsDb.Locations.First();
        _currentLocationId = firstLocation.Id;
    }

    public void SelectLocation(string id)
    {
        _currentLocationId = id;
    }

    public Enemy GetNextEnemy()
    {
        var availableEnemies = _enemyDb.Enemies
            .Where((enemy) => enemy.LocationId == _currentLocationId)
            .ToList();

        var enemy = Rnd.Choose(availableEnemies);

        return new Enemy(enemy);
    }

    public Sprite GetCurrentBg()
    {
        return _locationsDb.Locations
            .Where((x) => x.Id == _currentLocationId)
            .First().Background;
    }
}