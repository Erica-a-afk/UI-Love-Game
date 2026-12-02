using System;
using _Members.LYW._01.Scripts.Boss;
using DevLib.HashDataSystem;
using Unity.Behavior;
using Unity.Properties;
using UnityEngine;
using Action = Unity.Behavior.Action;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "CIH Land And Groggy", story: "[Boss] land and play [Animation] for [Duration] seconds", category: "Action", id: "bdfc42cb99014ec6acb938ce2c133002")]
public partial class CihGroggyAction : Action
{
    [SerializeReference] public BlackboardVariable<BossController> Boss = new();
    [SerializeReference] public BlackboardVariable<HashDataSO> Animation = new();
    [SerializeReference] public BlackboardVariable<float> Duration = new(6f);
    private CihBossFlight flight;
    private bool playing;
    private float endTime;

    protected override Status OnStart()
    {
        if (!Boss.Value) return Status.Failure;
        flight = Boss.Value.GetComponent<CihBossFlight>();
        if (!flight || !Animation.Value) return Status.Failure;
        playing = false;
        if (!flight.BeginLanding())
        {
            Debug.LogError("CIH Groggy: 보스 아래 Ground 레이어의 바닥을 확인하세요.");
            return Status.Failure;
        }
        return Status.Running;
    }

    protected override Status OnUpdate()
    {
        if (!flight.Landed) return Status.Running;
        if (!playing)
        {
            playing = true;
            flight.PlayAnimation(Animation.Value);
            endTime = Time.time + Duration.Value;
        }
        return Time.time >= endTime ? Status.Success : Status.Running;
    }

    protected override void OnEnd() { if (flight) flight.Hold(); }
}
