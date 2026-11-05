using _Members.LYW._01.Scripts.Boss;
using DevLib.HashDataSystem;
using System;
using _Members.LYW._01.Scripts;
using _Members.LYW._01.Scripts.AgentParts;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "PlayAnimation", story: "[Boss] play animation : [HashData] [PlayOneShot]", category: "Action", id: "3e2c468752dfed85844d4bfa26426c6b")]
public partial class PlayAnimationAction : Action
{
    [SerializeReference] public BlackboardVariable<BossController> Boss;
    [SerializeReference] public BlackboardVariable<HashDataSO> HashData;
    [SerializeReference] public BlackboardVariable<bool> PlayOneShot;

    private AgentRenderer renderer;
    private Status curStatus = Status.Running;
    
    protected override Status OnStart()
    {
        renderer = Boss.Value.GetModule<AgentRenderer>();
        renderer.OnAnimationEnd += OnAnimationEnd;
        renderer.PlayAnimation(HashData.Value.HashValue);
        return Status.Running;
    }

    protected override Status OnUpdate()
    {
        if (PlayOneShot.Value)
        {
            return Status.Success;
        }
        return curStatus;
    }

    protected override void OnEnd()
    {
        curStatus = Status.Running;
        renderer.OnAnimationEnd -= OnAnimationEnd;
    }

    private void OnAnimationEnd()
    {
        curStatus = Status.Success;
    }
}

