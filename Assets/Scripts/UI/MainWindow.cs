using UnityEngine;
using UnityEngine.UI;
using System.Linq;

public class MainWindow : MonoBehaviour
{
    [SerializeField] private Button _enemyButton;
    [SerializeField] private EnemyView _enemyView;
    [SerializeField] private EnemyDatabase _enemyDb;
    [SerializeField] private GoldBarView _goldBar;
    [SerializeField] private Player _player;
    [SerializeField] private StatsView _statsView;

    private Enemy _enemy;

    void Start()
    {
        _goldBar.UpdateGold(_player.Gold);
        InitializeEnemy();

        _statsView.UpdateTexts(_player);
        
        _enemyButton.onClick.AddListener(() =>
        {
            var dmg = _player.GetDamage();
            _enemy.Hit(dmg);
            _enemyView.ProcessHit(dmg);
            _enemyView.SetHp(_enemy.Hp, _enemy.MaxHp);

            //Debug.Log($"enemy hit: {dmg}");

            if (_enemy.Hp == 0)
            {
                _player.AddGold(_enemy.GetReward());
                _goldBar.UpdateGold(_player.Gold);
                InitializeEnemy();
            }
        });
    }

    private void InitializeEnemy()
    {
        _enemy = GetNextEnemy();
        _enemyView.SetImage(_enemy.Sprite);
        _enemyView.SetName(_enemy.Name);
        _enemyView.SetHp(_enemy.Hp, _enemy.MaxHp);
    }

    private Enemy GetNextEnemy()
    {
        var allEnemies = _enemyDb.Enemies.ToList();
        var randIdx = Random.Range(0, allEnemies.Count);

        return new Enemy(allEnemies[randIdx]);
    }
}
