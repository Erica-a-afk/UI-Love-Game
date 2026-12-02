using _Members.LYW._01.Scripts.Boss;
using System;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "ChangeBT", story: "Change [BossController] 's [BT]", category: "Action", id: "89abb75f806a5a64806e53df0cb673f0")]
public partial class ChangeBtAction : Action
{
    [SerializeReference] public BlackboardVariable<BossController> BossController;
    [SerializeReference] public BlackboardVariable<BehaviorGraph> BT;

    protected override Status OnStart()
    {
        return Status.Running;
    }

    protected override Status OnUpdate()
    {
        return Status.Success;
    }

    protected override void OnEnd()
    {
    }
}

