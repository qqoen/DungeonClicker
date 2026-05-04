using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class EnemyView : MonoBehaviour
{
    [SerializeField] private AudioSource _clickSfx;
    [SerializeField] private Image _image;
    [SerializeField] private Slider _enemyHpBar;
    [SerializeField] private TMP_Text _name;
    [SerializeField] private FlyingTextSpawner _flyingTextSpawner;

    public void SetImage(Sprite sprite)
    {
        _image.sprite = sprite;
    }

    public void SetName(string name)
    {
        _name.text = name;
    }

    public void SetHp(int cur, int max)
    {
        _enemyHpBar.value = cur / (float)max;
    }

    public void ProcessHit(int damage)
    {
        _clickSfx.pitch = Random.Range(0.9f, 1.1f);
        _clickSfx.Play();

        _flyingTextSpawner.SpawnText(damage.ToString(), transform);
    }
}
