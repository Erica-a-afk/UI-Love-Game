using UnityEngine;
using UnityEngine.Rendering;

namespace _Members.LYG.Effects
{
    [ExecuteAlways, DisallowMultipleComponent, RequireComponent(typeof(SpriteRenderer))]
    [AddComponentMenu("Effects/Sprite Vertex Afterimage")]
    [DefaultExecutionOrder(1000)]
    public sealed class SpriteVertexAfterimage : MonoBehaviour
    {
        [Header("Appearance")]
        [SerializeField] private Material trailMaterial;
        [SerializeField] private Color trailColor = new Color(0.05f, 0.85f, 1f, 0.65f);
        [SerializeField, Range(0.2f, 4f)] private float fadePower = 0.8f;
        [SerializeField, Range(1, 8)] private int bandPixels = 2;
        [SerializeField, Range(0, 0.85f)] private float raggedness = 0.45f;
        [SerializeField, Range(8, 48)] private int samples = 32;

        [Header("Motion (World Units)")]
        [Tooltip("부모 Rigidbody2D를 자동으로 찾습니다. 물리 이동은 프레임 간 위치 차이 대신 실제 속도를 사용합니다.")]
        [SerializeField] private Rigidbody2D velocitySource;
        [SerializeField] private bool useRigidbodyVelocity = true;
        [SerializeField] private bool emitting = true;
        [SerializeField] private bool horizontalOnly = true;
        [SerializeField, Min(0)] private float minimumSpeed = 0.2f;
        [SerializeField, Min(0.01f)] private float trailDuration = 0.18f;
        [SerializeField, Min(0.01f)] private float maximumLength = 2.2f;
        [Tooltip("잔상 방향과 길이가 새 이동 속도를 따라가는 반응 속도입니다. 낮을수록 이전 방향이 오래 남습니다.")]
        [SerializeField, Min(1)] private float response = 18f;
        [SerializeField, Min(0.1f)] private float teleportDistance = 5f;
        [SerializeField] private int sortingOrderOffset = -1;

        [Header("Mesh")]
        [SerializeField, Range(2, 32)] private int columns = 8;
        [SerializeField, Range(8, 128)] private int rows = 64;

        [Header("Preview (Scene View Only)")]
        [SerializeField] private bool previewInEditMode;
        [SerializeField] private Vector2 previewDirection = Vector2.right;
        [SerializeField, Min(0)] private float previewLength = 1.5f;

        private SpriteRenderer _source;
        private MeshRenderer _renderer;
        private Mesh _mesh;
        private GameObject _visual;
        private MaterialPropertyBlock _properties;
        private Sprite _sprite;
        private Vector3 _previousPosition;
        private Vector2 _direction = Vector2.right;
        private Vector2 _spriteSize;
        private Vector2 _spriteMinimum;
        private float _length;
        private int _builtColumns;
        private int _builtRows;
        private bool _validSprite;
        private bool _spriteDirty = true;

        private static readonly int MainTex = Shader.PropertyToID("_MainTex");
        private static readonly int TrailColor = Shader.PropertyToID("_TrailColor");
        private static readonly int SpriteRect = Shader.PropertyToID("_SpriteRect");
        private static readonly int SpritePixels = Shader.PropertyToID("_SpritePixels");
        private static readonly int UVOrigin = Shader.PropertyToID("_UVOrigin");
        private static readonly int UVAxisX = Shader.PropertyToID("_UVAxisX");
        private static readonly int UVAxisY = Shader.PropertyToID("_UVAxisY");
        private static readonly int TrailUV = Shader.PropertyToID("_TrailUV");
        private static readonly int SpriteFlip = Shader.PropertyToID("_SpriteFlip");
        private static readonly int Opacity = Shader.PropertyToID("_Opacity");
        private static readonly int FadePower = Shader.PropertyToID("_FadePower");
        private static readonly int BandPixels = Shader.PropertyToID("_BandPixels");
        private static readonly int Raggedness = Shader.PropertyToID("_Raggedness");
        private static readonly int Samples = Shader.PropertyToID("_Samples");

        public bool IsEmitting => emitting;
        public float CurrentLength => _length;

        public void SetEmitting(bool value) => emitting = value;

        public void ClearTrail()
        {
            _length = 0;
            _previousPosition = transform.position;
            if (_renderer != null)
                _renderer.enabled = false;
        }

        private void OnEnable()
        {
            _source = GetComponent<SpriteRenderer>();
            if (velocitySource == null)
                velocitySource = GetComponentInParent<Rigidbody2D>();
            _properties = new MaterialPropertyBlock();
            _previousPosition = transform.position;
            _sprite = null;
            _length = 0;
            EnsureResources();
        }

        private void EnsureResources()
        {
            if (trailMaterial == null)
                trailMaterial = Resources.Load<Material>("SpriteVertexAfterimage");
            if (trailMaterial == null)
                return;

            if (_visual == null)
            {
                _visual = new GameObject("Sprite Afterimage (Generated)")
                {
                    hideFlags = HideFlags.HideAndDontSave,
                    layer = gameObject.layer
                };
                _visual.transform.SetParent(transform, false);
                _visual.AddComponent<MeshFilter>();
                _renderer = _visual.AddComponent<MeshRenderer>();
                _renderer.shadowCastingMode = ShadowCastingMode.Off;
                _renderer.receiveShadows = false;
                _renderer.lightProbeUsage = LightProbeUsage.Off;
                _renderer.reflectionProbeUsage = ReflectionProbeUsage.Off;
                _renderer.enabled = false;
            }

            _renderer.sharedMaterial = trailMaterial;
            if (_mesh != null && _builtColumns == columns && _builtRows == rows)
                return;

            Release(_mesh);
            _builtColumns = columns;
            _builtRows = rows;
            _mesh = SpriteAfterimageMesh.Create(columns, rows);
            _visual.GetComponent<MeshFilter>().sharedMesh = _mesh;
        }

        private void LateUpdate()
        {
            if (_renderer == null || _renderer.sharedMaterial != trailMaterial ||
                _builtColumns != columns || _builtRows != rows)
            {
                EnsureResources();
                if (_renderer == null)
                    return;
            }

            bool playing = Application.IsPlaying(gameObject);
            if (playing)
                UpdateMotion();
            else
            {
                _direction = previewDirection.sqrMagnitude > 0.0001f ? previewDirection.normalized : Vector2.right;
                _length = previewInEditMode ? Mathf.Min(previewLength, maximumLength) : 0;
            }

            if (_spriteDirty || _source.sprite != _sprite)
                UpdateSprite();

            _renderer.enabled = _validSprite && _source.enabled && _length > 0.001f;
            if (!_renderer.enabled)
                return;

            RenderTrail();
        }

        private void UpdateMotion()
        {
            Vector3 movement = transform.position - _previousPosition;
            _previousPosition = transform.position;
            float deltaTime = Time.deltaTime;
            if (movement.sqrMagnitude > teleportDistance * teleportDistance)
            {
                ClearTrail();
                return;
            }
            if (deltaTime <= 0.000001f)
                return;

            Vector2 velocity = useRigidbodyVelocity && velocitySource != null && velocitySource.simulated
                ? velocitySource.linearVelocity
                : (Vector2)movement / deltaTime;
            if (horizontalOnly)
                velocity.y = 0;
            float speed = velocity.magnitude;
            Vector2 targetOffset = Vector2.zero;
            if (emitting && speed > minimumSpeed)
            {
                float targetLength = Mathf.Min((speed - minimumSpeed) * trailDuration, maximumLength);
                targetOffset = -velocity / speed * targetLength;
            }

            // Keep the previous vertical stretch after landing, then let it decay with the horizontal stretch.
            Vector2 offset = Vector2.Lerp(_direction * _length, targetOffset, 1 - Mathf.Exp(-response * deltaTime));
            _length = offset.magnitude;
            if (_length > 0.000001f)
                _direction = offset / _length;
        }

        private void UpdateSprite()
        {
            _sprite = _source.sprite;
            _spriteDirty = false;
            _validSprite = false;
            if (_sprite == null)
                return;

            if (_source.drawMode != SpriteDrawMode.Simple ||
                !SpriteAfterimageMesh.TryGetUVTransform(_sprite, out Vector2 origin, out Vector2 axisX, out Vector2 axisY))
            {
                Debug.LogWarning("Sprite Vertex Afterimage requires Simple draw mode and a non-tight Sprite Atlas. Disable Tight Packing on the atlas.", this);
                return;
            }

            _spriteSize = _sprite.rect.size / _sprite.pixelsPerUnit;
            _spriteMinimum = -_sprite.pivot / _sprite.pixelsPerUnit;
            _properties.SetTexture(MainTex, _sprite.texture);
            _properties.SetVector(SpriteRect, new Vector4(_spriteMinimum.x, _spriteMinimum.y, _spriteSize.x, _spriteSize.y));
            _properties.SetVector(SpritePixels, new Vector4(_sprite.rect.width, _sprite.rect.height, 0, 0));
            _properties.SetVector(UVOrigin, new Vector4(origin.x, origin.y, 0, 0));
            _properties.SetVector(UVAxisX, new Vector4(axisX.x, axisX.y, 0, 0));
            _properties.SetVector(UVAxisY, new Vector4(axisY.x, axisY.y, 0, 0));
            _validSprite = true;
        }

        private void RenderTrail()
        {
            Vector3 localTrail = transform.InverseTransformVector((Vector3)(_direction * _length));
            Vector2 flip = new Vector2(_source.flipX ? -1 : 1, _source.flipY ? -1 : 1);
            _properties.SetVector(TrailUV, new Vector4(localTrail.x / _spriteSize.x * flip.x, localTrail.y / _spriteSize.y * flip.y, 0, 0));
            _properties.SetVector(SpriteFlip, new Vector4(flip.x, flip.y, 0, 0));
            _properties.SetColor(TrailColor, trailColor);
            _properties.SetFloat(Opacity, _source.color.a * Mathf.Clamp01(_length / 0.08f));
            _properties.SetFloat(FadePower, fadePower);
            _properties.SetFloat(BandPixels, bandPixels);
            _properties.SetFloat(Raggedness, raggedness);
            _properties.SetFloat(Samples, samples);
            _renderer.SetPropertyBlock(_properties);
            _renderer.sortingLayerID = _source.sortingLayerID;
            _renderer.sortingOrder = _source.sortingOrder + sortingOrderOffset;
            _visual.layer = gameObject.layer;

            // GPU deformation does not update CPU culling bounds; include the whole stretched tail.
            Vector3 a = Vector2.Scale(_spriteMinimum, flip);
            Vector3 b = Vector2.Scale(_spriteMinimum + _spriteSize, flip);
            Vector3 minimum = Vector3.Min(a, b);
            Vector3 maximum = Vector3.Max(a, b);
            minimum = Vector3.Min(minimum, minimum + localTrail);
            maximum = Vector3.Max(maximum, maximum + localTrail);
            _mesh.bounds = new Bounds((minimum + maximum) * 0.5f, maximum - minimum + Vector3.one * 0.01f);
        }

        private void OnValidate()
        {
            columns = Mathf.Clamp(columns, 2, 32);
            rows = Mathf.Clamp(rows, 8, 128);
            maximumLength = Mathf.Max(0.01f, maximumLength);
            trailDuration = Mathf.Max(0.01f, trailDuration);
            response = Mathf.Max(1, response);
            minimumSpeed = Mathf.Max(0, minimumSpeed);
            teleportDistance = Mathf.Max(0.1f, teleportDistance);
            _spriteDirty = true;
        }

        private void OnDisable()
        {
            Release(_visual);
            Release(_mesh);
            _visual = null;
            _renderer = null;
            _mesh = null;
        }

        private static void Release(Object value)
        {
            if (value == null)
                return;
            if (Application.isPlaying)
                Destroy(value);
            else
                DestroyImmediate(value);
        }
    }
}
