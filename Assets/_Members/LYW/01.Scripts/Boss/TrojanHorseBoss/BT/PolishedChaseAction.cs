using System;
using Unity.Behavior;
using Unity.Properties;
using UnityEngine;
using Action = Unity.Behavior.Action;

namespace _Members.LYW.TrojanMotionPolish
{
    [Serializable, GeneratePropertyBag]
    [NodeDescription(name:"Polished Chase",story:"[Self] chase [Target] while out [Range]",category:"Action/Trojan Motion",id:"56630ba84c2c490db22c02d6a21305f9")]
    public partial class PolishedChaseAction : Action
    {
        [SerializeReference] public BlackboardVariable<GameObject> Self;
        [SerializeReference] public BlackboardVariable<GameObject> Target;
        [SerializeReference] public BlackboardVariable<float> Range;
        private TrojanBossMotionPolish _motion;
        protected override Status OnStart()
        {
            _motion = Self.Value.GetComponentInParent<TrojanBossMotionPolish>();
            _motion.BeginChase(Target.Value.transform, Range.Value);
            return _motion.ChaseFinished ? Status.Success : Status.Running;
        }
        protected override Status OnUpdate() => _motion.ChaseFinished ? Status.Success : Status.Running;
    }
}
