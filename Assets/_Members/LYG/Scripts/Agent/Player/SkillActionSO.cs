using UnityEngine;

namespace _Members.LYG.Scripts.Agent.Player
{
        public abstract class SkillActionSO : ScriptableObject
        {
                [field:SerializeField] public float Cooldown { get; private set; }
                [field:SerializeField] public Sprite Icon { get; private set; }
                
                public bool IsUsing { get; private set; }

                private float _cooldown;

                public virtual void OnUpdate()
                {
                        _cooldown = Mathf.Max(_cooldown - Time.deltaTime, 0f);
                }
                
                public abstract bool CanExecute();
                public abstract void Execute();
                public abstract void StopImmediately();
        }
}