using System;
using _Members.LYW._01.Scripts.Boss;
using DevLib.ModuleSystem;
using DG.Tweening;
using UnityEngine;

namespace _Members.LYW._01.Scripts.AgentParts
{
    public enum SpriteEffectType
    {
        None,
        AfterImage
    }
    
    [RequireComponent(typeof(Animator))]
    public class AgentRenderer : MonoModule
    {
        private SpriteRenderer sr;
        public Animator anim { get; private set; }
        
        public event Action OnAnimationEnd;
        [SerializeField] private UnityEngine.Events.UnityEvent onDeath = new();
        
        public event Func<ActionType, Collider2D> OnDamageCast;

        public event Action<ActionType> OnActionUse;

        public bool afterImage;
        public bool IActionableBoss;
        public float lastAfterImageTime;

        private void Awake()
        {
            sr = GetComponent<SpriteRenderer>();
            anim = GetComponent<Animator>();
        }

        private void Start()
        {
            if (sr == null)
            {
                sr = transform.Find("Right").GetComponentInChildren<SpriteRenderer>();
                if (sr == null)
                {
                    Debug.LogError(this.GetType().Name + " 의 SpriteRenderer가 null 입니다.");
                }
            }
            if (anim == null) Debug.LogError(this.GetType().Name + " 의 Animator가 null 입니다.");

            if (IActionableBoss) OnAnimationEnd += StopAllSpriteEffect;
        }

        private void Update()
        {
            if (afterImage && lastAfterImageTime + 0.02f < Time.time)
            {
                AfterImage();
                lastAfterImageTime = Time.time;
            }
        }

        public void SetSpriteRenderer(SpriteRenderer Sr)
        {
            this.sr = Sr;
        }
        
        private void AfterImage()
        {
            var obj = new GameObject("AfterImage");
            var copy = obj.AddComponent<SpriteRenderer>();

            obj.transform.SetPositionAndRotation(
                sr.transform.position,
                sr.transform.rotation
            );
            obj.transform.localScale = sr.transform.lossyScale;

            copy.sprite = sr.sprite;
            copy.sharedMaterial = sr.sharedMaterial;
            copy.flipX = sr.flipX;
            copy.flipY = sr.flipY;
            copy.sortingLayerID = sr.sortingLayerID;
            copy.sortingOrder = sr.sortingOrder - 1;

            Color color = sr.color;
            color.a *= 0.5f;
            copy.color = color;

            copy.DOFade(0f, 0.3f)
                .OnComplete(() => Destroy(obj));
        }

        private void StopAllSpriteEffect()
        {
            afterImage = false;
        }
        
        public void PlayAnimation(int hash)
        {
            anim.Play(hash);
        }
        
        private void OnActionUseTrigger(ActionType actionT)
        {
            OnActionUse?.Invoke(actionT);
        }
        
        private void OnDamageCastTrigger(ActionType actionT)
        {
            OnDamageCast?.Invoke(actionT);
        }

        private void OnDeathTrigger(ActionType actionT)
        {
            onDeath.Invoke();
            Destroy(Owner.gameObject);
        }
        
        private void OnAnimationEndTrigger()
        {
            OnAnimationEnd?.Invoke();
        }
    }
}