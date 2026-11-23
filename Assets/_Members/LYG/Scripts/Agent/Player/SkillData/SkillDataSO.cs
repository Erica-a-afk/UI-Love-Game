using UnityEngine;

namespace _Members.LYG.Scripts.Agent.Player.SkillData
{
        [CreateAssetMenu(fileName = "SkillDataSO", menuName = "Eric/Skill/SkillDataSO", order = 0)]
        public class SkillDataSO : ScriptableObject
        {
                public string Name { get; private set; }
                public string Description { get; private set; }
                public float Cooldown { get; private set; }

                public void Setting(string name, string description, float cooldown)
                {
                        Name = name;
                        Description = description;
                        Cooldown = cooldown;
                }
        }
}