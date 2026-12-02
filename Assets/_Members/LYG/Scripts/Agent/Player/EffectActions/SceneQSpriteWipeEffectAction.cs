using _Members.LYG.Effects;
using _Members.LYG.Scripts.Agent.Module;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;

namespace _Members.LYG.Scripts.Agent.Player.EffectActions
{
    [CreateAssetMenu(fileName = "PlayerSceneQSpriteWipeEffectAction", menuName = "Player/Effect/SceneQSpriteWipe", order = 6)]
    public sealed class SceneQSpriteWipeEffectAction : PlayerEffectAction
    {
        private const float MaskPadding = 0.01f;
        private const float DitherBand = 0.20f;
        private const float SpritePixelsPerDitherCell = 1.5f;
        private const int MaxMaskSize = 128;

        private static readonly byte[] BayerPattern =
        {
            0, 8, 2, 10,
            12, 4, 14, 6,
            3, 11, 1, 9,
            15, 7, 13, 5
        };

        private SpriteRenderer _source;
        private SpriteRenderer _visibleSprite;
        private SpriteVertexAfterimage _suspendedAfterimage;
        private GameObject _root;
        private SpriteMask _mask;
        private Sprite _maskSprite;
        private Texture2D _maskTexture;
        private bool _ownsVisibility;
        private bool _revealing;
        private float _duration = 0.24f;
        private float _elapsed;

        internal bool CanRender => _ownsVisibility && _root && _visibleSprite && _mask && HasSource();
        internal bool IsPhaseComplete => _elapsed >= _duration;

        internal void SetDuration(float duration)
        {
            _duration = Mathf.Max(0.01f, duration);
        }

        public override void Execute(IEffectModule module)
        {
            if (_ownsVisibility)
                return;

            base.Execute(module);
            _source = playerEffect ? playerEffect.Renderer?.SRenderer : null;
            if (!HasSource() || _source.forceRenderingOff)
                return;

            _root = new GameObject("Scene Q - Sprite Wipe");
            _root.layer = _source.gameObject.layer;
            if (_root.scene != _source.gameObject.scene)
                SceneManager.MoveGameObjectToScene(_root, _source.gameObject.scene);

            var group = _root.AddComponent<SortingGroup>();
            group.sortingLayerID = _source.sortingLayerID;
            group.sortingOrder = _source.sortingOrder;

            _visibleSprite = NewChild("Player Sprite").AddComponent<SpriteRenderer>();
            CopyAppearance(_visibleSprite);

            CreateMaskSprite();
            _mask = NewChild("Wipe Mask").AddComponent<SpriteMask>();
            _mask.sprite = _maskSprite;

            if (_source.TryGetComponent(out SpriteVertexAfterimage afterimage) && afterimage.enabled)
            {
                afterimage.ClearTrail();
                if (afterimage.IsEmitting)
                {
                    _suspendedAfterimage = afterimage;
                    afterimage.SetEmitting(false);
                }
            }

            _ownsVisibility = true;
            _source.forceRenderingOff = true;
            _revealing = false;
            _elapsed = 0f;
            Draw(0f, false);
        }

        public override void OnUpdate()
        {
            if (!CanRender || IsPhaseComplete)
                return;

            _elapsed = Mathf.Min(_elapsed + Time.unscaledDeltaTime, _duration);
            Draw(_elapsed / _duration, _revealing);
        }

        internal void StartReveal()
        {
            _revealing = true;
            _elapsed = 0f;
            Draw(0f, true);
        }

        private void Draw(float progress, bool revealing)
        {
            var sourceTransform = _source.transform;
            var spriteTransform = _visibleSprite.transform;
            _root.transform.position = sourceTransform.position;
            spriteTransform.SetPositionAndRotation(sourceTransform.position, sourceTransform.rotation);
            spriteTransform.localScale = sourceTransform.lossyScale;

            Bounds bounds = _visibleSprite.bounds;
            float bottom = bounds.min.y - MaskPadding;
            float top = bounds.max.y + MaskPadding;
            if (revealing)
                top = Mathf.Lerp(bottom, top, progress);

            float height = top - bottom;
            _visibleSprite.enabled = height > 0f && (revealing || progress < 1f);
            if (!_visibleSprite.enabled)
                return;

            _mask.alphaCutoff = revealing ? 0f : Mathf.Clamp01(progress);
            Transform maskTransform = _mask.transform;
            maskTransform.position = new Vector3(bounds.center.x, (bottom + top) * 0.5f, bounds.center.z);
            Vector2 maskSize = _maskSprite.bounds.size;
            maskTransform.localScale = new Vector3(
                (bounds.size.x + 2f * MaskPadding) / maskSize.x,
                height / maskSize.y,
                1f);
        }

        private void CreateMaskSprite()
        {
            Sprite sprite = _source.sprite;
            Vector2 pixelSize = sprite.bounds.size * sprite.pixelsPerUnit;
            int width = Mathf.Clamp(Mathf.CeilToInt(pixelSize.x / SpritePixelsPerDitherCell), 4, MaxMaskSize);
            int height = Mathf.Clamp(Mathf.CeilToInt(pixelSize.y / SpritePixelsPerDitherCell), 4, MaxMaskSize);
            var pixels = new Color32[width * height];

            for (int y = 0; y < height; y++)
            {
                float vertical = (y + 0.5f) / height;
                for (int x = 0; x < width; x++)
                {
                    int rank = BayerPattern[(y % 4) * 4 + x % 4];
                    float threshold = (rank + 0.5f) / 16f;
                    float cutoff = vertical - threshold * threshold * DitherBand;
                    byte alpha = (byte)Mathf.Clamp(Mathf.RoundToInt(cutoff * 255f), 1, 254);
                    pixels[y * width + x] = new Color32(255, 255, 255, alpha);
                }
            }

            _maskTexture = new Texture2D(width, height, TextureFormat.RGBA32, false, true)
            {
                filterMode = FilterMode.Point,
                wrapMode = TextureWrapMode.Clamp,
                hideFlags = HideFlags.DontSave
            };
            _maskTexture.SetPixels32(pixels);
            _maskTexture.Apply(false, true);
            _maskSprite = Sprite.Create(_maskTexture, new Rect(0f, 0f, width, height),
                new Vector2(0.5f, 0.5f), width, 0, SpriteMeshType.FullRect);
        }

        private bool HasSource()
        {
            return _source && _source.enabled && _source.gameObject.activeInHierarchy && _source.sprite;
        }

        private GameObject NewChild(string childName)
        {
            var child = new GameObject(childName);
            child.layer = _source.gameObject.layer;
            child.transform.SetParent(_root.transform, false);
            return child;
        }

        private void CopyAppearance(SpriteRenderer copy)
        {
            copy.sprite = _source.sprite;
            copy.sharedMaterial = _source.sharedMaterial;
            copy.color = _source.color;
            copy.flipX = _source.flipX;
            copy.flipY = _source.flipY;
            copy.drawMode = _source.drawMode;
            copy.size = _source.size;
            copy.tileMode = _source.tileMode;
            copy.adaptiveModeThreshold = _source.adaptiveModeThreshold;
            copy.spriteSortPoint = _source.spriteSortPoint;
            copy.renderingLayerMask = _source.renderingLayerMask;
            copy.sortingLayerID = _source.sortingLayerID;
            copy.maskInteraction = SpriteMaskInteraction.VisibleInsideMask;

            var properties = new MaterialPropertyBlock();
            _source.GetPropertyBlock(properties);
            if (!properties.isEmpty)
                copy.SetPropertyBlock(properties);
        }

        public override void EndEffect()
        {
            if (_root)
            {
                _root.SetActive(false);
                Release(_root);
                _root = null;
            }

            if (_maskSprite)
            {
                Release(_maskSprite);
                _maskSprite = null;
            }

            if (_maskTexture)
            {
                Release(_maskTexture);
                _maskTexture = null;
            }

            if (_ownsVisibility && _source)
                _source.forceRenderingOff = false;
            _ownsVisibility = false;
            _source = null;
            _visibleSprite = null;
            _mask = null;
            playerEffect = null;

            if (_suspendedAfterimage)
            {
                _suspendedAfterimage.ClearTrail();
                _suspendedAfterimage.SetEmitting(true);
            }
            _suspendedAfterimage = null;
        }

        private void OnDisable()
        {
            EndEffect();
        }

        private static void Release(Object value)
        {
            if (Application.isPlaying)
                Destroy(value);
            else
                DestroyImmediate(value);
        }
    }
}

