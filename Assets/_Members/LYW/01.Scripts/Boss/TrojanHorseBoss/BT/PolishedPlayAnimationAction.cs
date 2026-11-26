using System;
using Unity.Behavior;
using Unity.Properties;
using UnityEngine;
using DevLib.HashDataSystem;
using _Members.LYW._01.Scripts.Boss;
using Action = Unity.Behavior.Action;

namespace _Members.LYW.TrojanMotionPolish
{
    [Serializable, GeneratePropertyBag]
    [NodeDescription(name:"Polished PlayAnimation",story:"[Boss] play animation : [HashData] [PlayOneShot]",category:"Action/Trojan Motion",id:"42a72ead6bb94ca999665568f748be41")]
    public partial class PolishedPlayAnimationAction : Action
    {
        [SerializeReference] public BlackboardVariable<BossController> Boss;
        [SerializeReference] public BlackboardVariable<HashDataSO> HashData;
        [SerializeReference] public BlackboardVariable<bool> PlayOneShot;
        private TrojanBossMotionPolish _motion;
        protected override Status OnStart()
        {
            _motion = Boss.Value.GetComponent<TrojanBossMotionPolish>();
            _motion.Play(HashData.Value.HashName);
            return PlayOneShot.Value ? Status.Success : Status.Running;
        }
        protected override Status OnUpdate() => _motion.Finished ? Status.Success : Status.Running;
    }
}
