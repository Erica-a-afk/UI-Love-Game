using DevLib.HashDataSystem;
using System;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "Check Flip", story: "Check Flip And Play [FlipAnimation]", category: "Action", id: "09ee5973990fb849738d25caeb182143")]
public partial class CheckFlipAction : Action
{
    [SerializeReference] public BlackboardVariable<HashDataSO> FlipAnimation;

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

