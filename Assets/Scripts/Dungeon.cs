using UnityEngine;
using System.Linq;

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
        var allEnemies = _enemyDb.Enemies.ToList();
        var randIdx = Random.Range(0, allEnemies.Count);

        return new Enemy(allEnemies[randIdx]);
    }

    public Sprite GetCurrentBg()
    {
        return _locationsDb.Locations
            .Where((x) => x.Id == _currentLocationId)
            .First().Background;
    }
}