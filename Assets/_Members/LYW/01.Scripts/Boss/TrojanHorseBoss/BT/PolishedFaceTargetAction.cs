using System;
using Unity.Behavior;
using Unity.Properties;
using UnityEngine;
using DevLib.HashDataSystem;
using Action = Unity.Behavior.Action;

namespace _Members.LYW.TrojanMotionPolish
{
    [Serializable, GeneratePropertyBag]
    [NodeDescription(name:"Polished FaceTarget",story:"[Self] face [Target] anim : [Anim]",category:"Action/Trojan Motion",id:"e81a929f3b0740848f7ebd667f5479cb")]
    public partial class PolishedFaceTargetAction : Action
    {
        [SerializeReference] public BlackboardVariable<GameObject> Self;
        [SerializeReference] public BlackboardVariable<GameObject> Target;
        [SerializeReference] public BlackboardVariable<HashDataSO> Anim;
        private TrojanBossMotionPolish _motion;
        protected override Status OnStart()
        {
            _motion = Self.Value.GetComponentInParent<TrojanBossMotionPolish>();
            return _motion.BeginTurn(Target.Value.transform) ? Status.Success : Status.Running;
        }
        protected override Status OnUpdate() => _motion.Finished ? Status.Success : Status.Running;
    }
}
