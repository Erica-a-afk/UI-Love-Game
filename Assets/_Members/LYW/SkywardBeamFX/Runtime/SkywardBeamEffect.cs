using UnityEngine;

namespace LYW.SkywardBeamFX
{
    public class SkywardBeamEffect : MonoBehaviour
    {
        public bool playOnEnable = true;
        [Min(0.1f)] public float height = 42f;
        [Min(0.1f)] public float width = 9.5f;
        [Min(0.01f)] public float chargeTime = 0.48f;
        [Min(0.01f)] public float riseTime = 0.07f;
        [Min(0.01f)] public float holdTime = 1.5f;
        [Min(0.01f), InspectorName("Close Time")] public float fadeTime = 0.3f;

        [Header("Prefab references")]
        public MeshRenderer beam;
        public MeshRenderer originGlow;
        public ParticleSystem sparks;

        public event System.Action Played;
        public bool IsPlaying { get; private set; }
        public float Age { get; private set; }
        public float Duration => chargeTime + riseTime + holdTime + fadeTime;
        public float ShotAge => Age - chargeTime;
        public float Charge => IsPlaying ? Mathf.Clamp01(Age / chargeTime) : 0;

        private MaterialPropertyBlock properties;
        private bool fired;
        private static readonly int Clock = Shader.PropertyToID("_Clock");
        private static readonly int Strength = Shader.PropertyToID("_Strength");
        private static readonly int Aspect = Shader.PropertyToID("_Aspect");
        private static readonly int Shot = Shader.PropertyToID("_ShotAge");

        private void OnEnable()
        {
            if (playOnEnable) Play();
        }

        private void OnDisable() => Stop();
        private void Update() => Advance(Time.deltaTime);

        [ContextMenu("Play effect")]
        public void Play()
        {
            if (!beam || !originGlow || !sparks)
            {
                Debug.LogError("Use the SkywardBeam prefab, or assign its three references.", this);
                return;
            }

            properties ??= new MaterialPropertyBlock();
            sparks.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
            Age = 0;
            fired = false;
            IsPlaying = true;
            Draw();
            Played?.Invoke();
        }

        [ContextMenu("Stop effect")]
        public void Stop()
        {
            IsPlaying = false;
            if (beam) beam.enabled = false;
            if (originGlow) originGlow.enabled = false;
            if (sparks) sparks.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
        }

        private void Advance(float deltaTime)
        {
            if (!IsPlaying) return;
            Age += deltaTime;
            if (Age >= Duration) { Stop(); return; }
            Draw();
        }

        private void Draw()
        {
            float shot = ShotAge;
            float open = 1 - Mathf.SmoothStep(0, 1, (shot - riseTime - holdTime) / fadeTime);
            float motionTime = Mathf.Clamp(shot, 0, riseTime + holdTime);
            if (shot >= 0 && !fired)
            {
                fired = true;
                sparks.Play();
                sparks.Emit(144);
            }
            if (shot >= riseTime + holdTime && sparks.isEmitting)
                sparks.Stop(true, ParticleSystemStopBehavior.StopEmitting);

            float rise = 1 - Mathf.Pow(1 - Mathf.Clamp01(shot / riseTime), 6);
            float slam = Mathf.Exp(-motionTime * 18);
            float recoil = Mathf.Pow(0.5f + Mathf.Sin(motionTime * 92) * 0.5f, 6) * Mathf.Exp(-motionTime * 6);
            float impact = Mathf.Exp(-motionTime * 8);
            float turbulence = 1 + (Mathf.PerlinNoise(motionTime * 15, 3) - 0.5f) * 0.16f;
            beam.transform.localScale = new Vector3(width * (1 + slam * 0.85f + recoil * 0.14f) * turbulence * open, height * rise, 1);
            beam.enabled = shot >= 0;
            SetProperties(beam, 1 + impact * 0.6f);

            float pulse = 0.96f + Mathf.Sin(Age * 35) * 0.04f;
            float glowSize = width * (shot < 0 ? 0.95f : 0.65f + impact * 1.2f) * open;
            originGlow.enabled = true;
            originGlow.transform.localScale = new Vector3(glowSize, glowSize, 1);
            originGlow.transform.localPosition = new Vector3(0, -glowSize * 0.5f, -0.02f);
            SetProperties(originGlow, shot < 0 ? pulse : 1 + impact * 0.5f);
        }

        private void SetProperties(Renderer renderer, float strength)
        {
            renderer.GetPropertyBlock(properties);
            properties.SetFloat(Clock, Age);
            properties.SetFloat(Strength, strength);
            properties.SetFloat(Aspect, renderer.transform.localScale.y / Mathf.Max(renderer.transform.localScale.x, 0.001f));
            properties.SetFloat(Shot, ShotAge);
            renderer.SetPropertyBlock(properties);
        }
    }
}
