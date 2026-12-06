using System;
using UnityEngine;

namespace _Members.LYG.Scripts.Agent.Player.SkillActions
{
        public abstract class SkillActionSO : ScriptableObject
        {
                [field: SerializeField] public string Name { get; private set; }
                [field: SerializeField] public float Cooldown { get; private set; }
                [field:SerializeField] public string Description { get; private set; }
                [field: SerializeField] public Sprite Icon { get; private set; }

                private float _cooldown;


                public virtual bool RequiresCastState => true;
                public virtual bool IsUsing { get; protected set; }
                public bool IsCooldown => _cooldown > 0f;

                public event Action SkillEndHandled;
                public event Action SkillUsed;
                public event Action CooldownCompleted;

                public float NormalizedCooldown
                {
                        get
                        {
                                if (Cooldown == 0)
                                        return 0;

                                return _cooldown / Cooldown;
                        }
                }

                public virtual void OnUpdate()
                {
                        bool wasCooling = IsCooldown;
                        _cooldown = Mathf.Max(_cooldown - Time.deltaTime, 0f);
                        if (wasCooling && !IsCooldown)
                                CooldownCompleted?.Invoke();
                }

                public abstract bool CanExecute();

                public virtual void Execute(GameObject owner)
                {
                        _cooldown = Cooldown;
                        SkillUsed?.Invoke();
                }
                public abstract void StopImmediately();

                public void ResetRuntimeState()
                {
                        StopImmediately();
                        _cooldown = 0f;
                        IsUsing = false;
                }

                public void SkillEnd()
                {
                        IsUsing = false;
                        SkillEndHandled?.Invoke();
                }
        }
}
