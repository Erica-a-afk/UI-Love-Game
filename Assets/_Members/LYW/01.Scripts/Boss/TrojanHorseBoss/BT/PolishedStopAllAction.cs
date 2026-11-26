using System;
using Unity.Behavior;
using Unity.Properties;
using UnityEngine;
using Action = Unity.Behavior.Action;

namespace _Members.LYW.TrojanMotionPolish
{
    [Serializable, GeneratePropertyBag]
    [NodeDescription(name:"Polished StopAll",story:"Stop All by [Self]",category:"Action/Trojan Motion",id:"3150c1d071c94b3589a45e5e7161a325")]
    public partial class PolishedStopAllAction : Action
    {
        [SerializeReference] public BlackboardVariable<GameObject> Self;
        protected override Status OnStart()
        {
            Self.Value.GetComponentInParent<TrojanBossMotionPolish>().Hold();
            return Status.Success;
        }
    }
}
