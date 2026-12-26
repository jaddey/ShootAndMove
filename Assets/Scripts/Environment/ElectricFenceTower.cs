using UnityEngine;

/// <summary>
/// One node in an electric-fence chain. Assign NextTower on each node to connect
/// A -> B -> C. Every node creates the live electric segment to its successor.
/// </summary>
[DisallowMultipleComponent]
public class ElectricFenceTower : MonoBehaviour
{
    [Header("Chain")]
    [SerializeField] private ElectricFenceTower _nextTower;
    [SerializeField, Min(0.05f)] private float _barrierWidth = 0.28f;

    [Header("Damage")]
    [SerializeField, Range(0.01f, 1f)] private float _damagePercentOfMaxHealth = 0.4f;
    [SerializeField, Min(0f)] private float _knockbackSpeed = 12f;
    [SerializeField, Min(0.1f)] private float _damageCooldown = 1.1f;

    [Header("Visuals")]
    [SerializeField, Min(2)] private int _zigzagPoints = 18;
    [SerializeField, Min(0f)] private float _jitter = 0.22f;
    [SerializeField, Min(0.01f)] private float _flickerSpeed = 18f;
    [SerializeField] private Color _coreColor = new Color(0.55f, 0.95f, 1f, 1f);
    [SerializeField] private Color _glowColor = new Color(0.08f, 0.55f, 1f, 0.75f);

    private Transform _segmentRoot;
    private LineRenderer _glowLine;
    private LineRenderer _coreLine;
    private ParticleSystem _sparks;
    private BoxCollider2D _damageTrigger;
    private float _seed;

    public ElectricFenceTower NextTower
    {
        get => _nextTower;
        set { _nextTower = value; RefreshSegment(); }
    }

    private void Awake()
    {
        _seed = Random.value * 100f;
        RefreshSegment();
    }

    private void OnEnable() { if (Application.isPlaying) RefreshSegment(); }

    private void OnDestroy()
    {
        if (_segmentRoot != null) Destroy(_segmentRoot.gameObject);
    }

    private void LateUpdate()
    {
        if (_nextTower == null)
        {
            if (_segmentRoot != null) _segmentRoot.gameObject.SetActive(false);
            return;
        }

        if (_segmentRoot == null) CreateSegment();
        UpdateSegmentGeometry();
        _segmentRoot.gameObject.SetActive(true);
        AnimateLightning();
    }

    private void RefreshSegment()
    {
        if (!Application.isPlaying) return;
        if (_nextTower == null)
        {
            if (_segmentRoot != null) _segmentRoot.gameObject.SetActive(false);
            return;
        }
        if (_segmentRoot == null) CreateSegment();
    }

    private void CreateSegment()
    {
        if (_nextTower == null || _segmentRoot != null) return;

        GameObject root = new GameObject("Electric Barrier Segment");
        _segmentRoot = root.transform;
        _segmentRoot.SetParent(transform, false);

        _damageTrigger = root.AddComponent<BoxCollider2D>();
        _damageTrigger.isTrigger = true;
        Rigidbody2D body = root.AddComponent<Rigidbody2D>();
        body.bodyType = RigidbodyType2D.Kinematic;
        body.gravityScale = 0f;
        ElectricFenceDamageTrigger damageHandler = root.AddComponent<ElectricFenceDamageTrigger>();
        damageHandler.Initialize(this);

        _glowLine = CreateLine("Electric Glow", 0.34f, _glowColor, 12);
        _coreLine = CreateLine("Electric Core", 0.105f, _coreColor, 13);
        _sparks = CreateSparks(root.transform);
        UpdateSegmentGeometry();
    }

    private LineRenderer CreateLine(string lineName, float width, Color color, int sortingOrder)
    {
        GameObject lineObject = new GameObject(lineName);
        lineObject.transform.SetParent(_segmentRoot, false);
        LineRenderer line = lineObject.AddComponent<LineRenderer>();
        line.useWorldSpace = false;
        line.positionCount = _zigzagPoints;
        line.startWidth = width;
        line.endWidth = width * 0.55f;
        line.numCapVertices = 4;
        line.numCornerVertices = 2;
        line.sortingOrder = sortingOrder;
        line.material = new Material(Shader.Find("Sprites/Default"));
        line.startColor = color;
        line.endColor = color;
        return line;
    }

    private ParticleSystem CreateSparks(Transform parent)
    {
        GameObject go = new GameObject("Electric Sparks");
        go.transform.SetParent(parent, false);
        ParticleSystem ps = go.AddComponent<ParticleSystem>();
        var main = ps.main;
        main.loop = true;
        main.startLifetime = new ParticleSystem.MinMaxCurve(0.12f, 0.38f);
        main.startSpeed = new ParticleSystem.MinMaxCurve(0.4f, 2.2f);
        main.startSize = new ParticleSystem.MinMaxCurve(0.035f, 0.11f);
        main.startColor = new ParticleSystem.MinMaxGradient(_coreColor, _glowColor);
        main.simulationSpace = ParticleSystemSimulationSpace.Local;
        main.maxParticles = 180;
        var emission = ps.emission;
        emission.rateOverTime = 38f;
        var shape = ps.shape;
        shape.shapeType = ParticleSystemShapeType.Box;
        shape.scale = new Vector3(1f, _barrierWidth * 1.8f, 0.05f);
        var renderer = go.GetComponent<ParticleSystemRenderer>();
        renderer.material = new Material(Shader.Find("Sprites/Default"));
        renderer.sortingOrder = 14;
        ps.Play();
        return ps;
    }

    private void UpdateSegmentGeometry()
    {
        if (_segmentRoot == null || _nextTower == null) return;
        Vector3 start = transform.position;
        Vector3 end = _nextTower.transform.position;
        Vector3 delta = end - start;
        float length = delta.magnitude;
        _segmentRoot.position = (start + end) * 0.5f;
        _segmentRoot.rotation = Quaternion.FromToRotation(Vector3.right, delta.sqrMagnitude > 0.0001f ? delta : Vector3.right);

        _damageTrigger.size = new Vector2(length, _barrierWidth * 1.6f);
        _damageTrigger.offset = Vector2.zero;
        if (_sparks != null)
        {
            var shape = _sparks.shape;
            shape.scale = new Vector3(length, _barrierWidth * 1.8f, 0.05f);
        }
        if (_glowLine != null) _glowLine.positionCount = _zigzagPoints;
        if (_coreLine != null) _coreLine.positionCount = _zigzagPoints;
    }

    private void AnimateLightning()
    {
        if (_nextTower == null || _glowLine == null || _coreLine == null) return;
        float length = Vector3.Distance(transform.position, _nextTower.transform.position);
        float time = Time.time * _flickerSpeed + _seed;
        for (int i = 0; i < _zigzagPoints; i++)
        {
            float t = i / (float)(_zigzagPoints - 1);
            float envelope = Mathf.Sin(t * Mathf.PI);
            float noise = (Mathf.PerlinNoise(t * 11f + time, _seed) - 0.5f) * 2f;
            float secondary = Mathf.Sin(t * 39f - time * 1.7f) * 0.45f;
            float y = (noise + secondary) * _jitter * envelope;
            Vector3 point = new Vector3((t - 0.5f) * length, y, -0.08f);
            _glowLine.SetPosition(i, point);
            _coreLine.SetPosition(i, point + new Vector3(0f, 0f, -0.015f));
        }

        float pulse = 0.72f + Mathf.PingPong(Time.time * 3.7f + _seed, 0.28f);
        _glowLine.startWidth = 0.34f * pulse;
        _glowLine.endWidth = 0.19f * pulse;
        _coreLine.startWidth = 0.105f * pulse;
        _coreLine.endWidth = 0.06f * pulse;
    }

    public void ShockPlayer(PlayerHealth player)
    {
        if (player == null || !player.IsAlive) return;
        Vector2 start = transform.position;
        Vector2 end = _nextTower != null ? (Vector2)_nextTower.transform.position : start + Vector2.right;
        Vector2 closestPoint = start + Vector2.Dot((Vector2)player.transform.position - start, (end - start).normalized) * (end - start).normalized;
        closestPoint = Vector2.ClampMagnitude(closestPoint - start, Vector2.Distance(start, end)) + start;
        Vector2 direction = ((Vector2)player.transform.position - closestPoint).normalized;
        if (direction.sqrMagnitude < 0.001f)
        {
            Vector2 segmentDirection = (end - start).normalized;
            direction = new Vector2(-segmentDirection.y, segmentDirection.x);
            if (Vector2.Dot(direction, (Vector2)player.transform.position - (start + end) * 0.5f) < 0f)
                direction = -direction;
        }

        // Damage may be rejected by the player's brief invulnerability window.
        // The fence's physical shove is independent and always sets the same launch speed.
        player.TakeDamage(player.MaxHealth * _damagePercentOfMaxHealth, direction, 0f);
        player.ApplyForcedKnockback(direction, _knockbackSpeed);
    }

    private void OnDrawGizmosSelected()
    {
        if (_nextTower == null) return;
        Gizmos.color = new Color(0.15f, 0.75f, 1f, 0.8f);
        Gizmos.DrawLine(transform.position, _nextTower.transform.position);
    }
}
