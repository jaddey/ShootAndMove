using UnityEngine;

/// <summary>Moves floating score text upward, fades it out and keeps it facing the camera.</summary>
public class FloatingScoreText : MonoBehaviour
{
    [SerializeField] private float _riseSpeed = 1.1f;
    [SerializeField] private float _lifetime = 1f;
    private TextMesh _text;
    private Color _startColor;
    private float _elapsed;

    private void Awake()
    {
        _text = GetComponent<TextMesh>();
        if (_text != null) _startColor = _text.color;
    }

    private void Update()
    {
        _elapsed += Time.deltaTime;
        transform.position += Vector3.up * (_riseSpeed * Time.deltaTime);
        Camera cam = Camera.main;
        if (cam != null)
            transform.rotation = Quaternion.LookRotation(-cam.transform.forward, cam.transform.up);

        if (_text != null)
        {
            Color c = _startColor;
            c.a = 1f - Mathf.Clamp01(_elapsed / _lifetime);
            _text.color = c;
        }

        if (_elapsed >= _lifetime)
            Destroy(gameObject);
    }
}