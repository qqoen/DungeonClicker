using UnityEngine;
using UnityEngine.UI;
using System.Linq;

public class MainWindow : MonoBehaviour
{
    [SerializeField] private Button _enemyButton;
    [SerializeField] private EnemyView _enemyView;
    [SerializeField] private GoldBarView _goldBar;
    [SerializeField] private Player _player;
    [SerializeField] private StatsView _statsView;
    [SerializeField] private ShopView _shopView;
    [SerializeField] private Slider _energyBar;
    [SerializeField] private Dungeon _dungeon;
    [SerializeField] private Image _locationBg;
    [SerializeField] private LocationsDatabase _locationsDb;
    [SerializeField] private LocationsListView _locationsList;

    private Enemy _enemy;

    void Start()
    {
        _goldBar.UpdateGold(_player.Gold);
        _statsView.UpdateTexts(_player);

        _shopView.Initialize(() =>
        {
            _goldBar.UpdateGold(_player.Gold);
            _statsView.UpdateTexts(_player);
        });
        
        _enemyButton.onClick.AddListener(ProcessHit);

        var firstLocation = _locationsDb.Locations.First();
        _player.TryBuyLocation(firstLocation);
        _dungeon.Initialize();
        _locationBg.sprite = _dungeon.GetCurrentBg();

        _locationsList.Initialize(() =>
        {
            _locationBg.sprite = _dungeon.GetCurrentBg();
        });

        InitializeEnemy();
    }

    void Update()
    {
        UpdateEnergy();
    }

    private void ProcessHit()
    {
        if (_player.CanHit)
        {
            var (dmg, isCrit) = _player.GetDamage();
            _player.ProcessHit();

            _enemy.Hit(dmg);
            _enemyView.ProcessHit(dmg, isCrit);
            _enemyView.SetHp(_enemy.Hp, _enemy.MaxHp);

            if (_enemy.Hp == 0)
            {
                _player.AddGold(_enemy.GetReward());
                _goldBar.UpdateGold(_player.Gold);
                InitializeEnemy();
            }
        }
    }

    private void InitializeEnemy()
    {
        _enemy = _dungeon.GetNextEnemy();
        _enemyView.SetImage(_enemy.Sprite);
        _enemyView.SetName(_enemy.Name);
        _enemyView.SetHp(_enemy.Hp, _enemy.MaxHp);
    }

    private void UpdateEnergy()
    {
        _energyBar.value = _player.Energy / (float)_player.MaxEnergy;
    }
}
