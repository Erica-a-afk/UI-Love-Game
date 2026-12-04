using _Members.LYG.Scripts.Agent.Module;
using UnityEngine;

namespace _Members.LYG.Scripts.Agent.Player.EffectActions
{
        [CreateAssetMenu(fileName = "PlayerDeadEffectAction", menuName = "Player/Effect/Dead")]
        public class PlayerDeadEffectAction : EffectAction
        {
                [SerializeField] private Material glitchMaterial;
                [SerializeField] private Material outlineMaterial;

                private static readonly int EffectStrength = Shader.PropertyToID("_EffectStrength");

                public override void Execute(IEffectModule module)
                {
                        base.Execute(module);
                        EnableEffect(glitchMaterial, nameof(glitchMaterial));
                        EnableEffect(outlineMaterial, nameof(outlineMaterial));
                }

                private void EnableEffect(Material material, string fieldName)
                {
                        if (material == null || !material.HasProperty(EffectStrength))
                        {
                                Debug.LogWarning($"{name}: {fieldName}에 _EffectStrength가 있는 필터 머티리얼을 연결해주세요.", this);
                                return;
                        }

                        material.SetFloat(EffectStrength, 1f);
                }
        }
}
