using System;
using UnityEngine;

namespace _Members.LYG.Scripts.Agent.Player.SkillActions
{
        public abstract class SkillActionSO : ScriptableObject
        {
                [field: SerializeField] public float Cooldown { get; private set; }
                [field: SerializeField] public Sprite Icon { get; private set; }

                private float _cooldown;

                public virtual bool IsUsing { get; protected set; }

                public event Action SkillEndHandled;

                public virtual void OnUpdate()
                {
                        _cooldown = Mathf.Max(_cooldown - Time.deltaTime, 0f);
                }

                public abstract bool CanExecute();
                public abstract void Execute(GameObject owner);
                public abstract void StopImmediately();

                public void SkillEnd()
                {
                        IsUsing = false;
                        SkillEndHandled?.Invoke();
                }
        }
}