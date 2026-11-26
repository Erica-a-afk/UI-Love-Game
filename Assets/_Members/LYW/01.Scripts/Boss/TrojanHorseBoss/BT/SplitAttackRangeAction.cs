using System;
using Unity.Behavior;
using Unity.Properties;
using UnityEngine;

namespace _Members.LYW.TrojanMotionPolish
{
    [Serializable, GeneratePropertyBag]
    [NodeDescription(name: "Split Attack Range", story: "[Range] to max [Maximum] min [Minimum]", category: "Action/Trojan Motion", id: "247b973be6c4496bbcf4b34555229cd0")]
    public partial class SplitAttackRangeAction : Unity.Behavior.Action
    {
        [SerializeReference] public BlackboardVariable<Vector2> Range;
        [SerializeReference] public BlackboardVariable<float> Maximum;
        [SerializeReference] public BlackboardVariable<float> Minimum;

        protected override Status OnStart()
        {
            // Vector2: X는 최대 거리, Y는 최소 거리. 실제 거리 비교는 BT 기본 조건에서 한다.
            Maximum.Value = Range.Value.x;
            Minimum.Value = Range.Value.y;
            return Status.Success;
        }
    }
}
