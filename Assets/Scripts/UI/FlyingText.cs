using TMPro;
using UnityEngine;

public class FlyingText : MonoBehaviour
{
    [SerializeField] private TMP_Text _text;
    [Min(0)]
    [SerializeField] private float _duration = 2;
    [Min(1)]
    [SerializeField] private float _speed = 40;

    private float _elapsed = 0;
    private bool _started = false;

    public void Initialize(string text, Color color)
    {
        _text.text = text;
        _text.color = color;
        _started = true;
    }

    void Update()
    {
        if (_started)
        {
            _elapsed += Time.deltaTime;

            transform.Translate(new Vector3(0, _speed * Time.deltaTime));

            if (_elapsed > _duration)
            {
                Destroy(gameObject);
            }
        }
    }
}
