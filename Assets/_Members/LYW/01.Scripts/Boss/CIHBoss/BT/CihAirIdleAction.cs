using System;
using _Members.LYW._01.Scripts.Boss;
using Unity.Behavior;
using Unity.Properties;
using UnityEngine;
using Action = Unity.Behavior.Action;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "CIH Air Idle", story: "[Boss] swim in the air for [Duration] seconds", category: "Action", id: "bdfc42cb99014ec6acb938ce2c133001")]
public partial class CihAirIdleAction : Action
{
    [SerializeReference] public BlackboardVariable<BossController> Boss = new();
    [SerializeReference] public BlackboardVariable<float> Duration = new(3f);
    private CihBossFlight flight;
    private float endTime;

    protected override Status OnStart()
    {
        if (!Boss.Value) return Status.Failure;
        flight = Boss.Value.GetComponent<CihBossFlight>();
        if (!flight) return Status.Failure;
        flight.BeginWander();
        endTime = Time.time + Duration.Value;
        return Status.Running;
    }

    protected override Status OnUpdate() => Time.time >= endTime ? Status.Success : Status.Running;
    protected override void OnEnd() { if (flight) flight.Hold(); }
}
