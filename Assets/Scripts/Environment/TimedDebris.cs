using UnityEngine;

/// <summary>Short-lived cosmetic fragments that shrink away after a pickup breaks.</summary>
public class TimedDebris : MonoBehaviour
{
    [SerializeField, Min(0.1f)] private float lifetime = 3f;
    private float _elapsed;
    private Vector3[] _initialScales;
    private Transform[] _pieces;

    private void Start()
    {
        _pieces = new Transform[transform.childCount];
        _initialScales = new Vector3[transform.childCount];
        for (int i = 0; i < transform.childCount; i++)
        {
            _pieces[i] = transform.GetChild(i);
            _initialScales[i] = _pieces[i].localScale;
        }
    }

    private void Update()
    {
        _elapsed += Time.deltaTime;
        float progress = Mathf.Clamp01(_elapsed / lifetime);
        float scale = 1f - progress;
        for (int i = 0; i < _pieces.Length; i++)
            if (_pieces[i] != null) _pieces[i].localScale = _initialScales[i] * scale;
        if (_elapsed >= lifetime) Destroy(gameObject);
    }
}
