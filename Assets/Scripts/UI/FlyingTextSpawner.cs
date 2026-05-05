using UnityEngine;

public class FlyingTextSpawner : MonoBehaviour
{
    [SerializeField] private FlyingText _prefab;
    [SerializeField] private int _spread = 100;

    public void SpawnText(string text, Transform parent, Color color)
    {
        var x = Random.Range(-_spread, _spread);
        var y = Random.Range(-_spread, _spread);

        var flyingText = Instantiate(_prefab, parent);
        flyingText.transform.localPosition = new Vector3(x, y);
        flyingText.Initialize(text, color);
    }
}
