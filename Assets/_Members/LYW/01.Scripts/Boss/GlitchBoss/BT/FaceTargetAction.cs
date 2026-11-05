using System;
using _Members.LYW._01.Scripts;
using _Members.LYW._01.Scripts.AgentParts;
using _Members.LYW._01.Scripts.Boss;
using DevLib.ModuleSystem;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "FaceTarget", story: "[Self] face [Target]", category: "Action", id: "9de1e3aee203efb8b987760ddf1a9e6e")]
public partial class FaceTargetAction : Action
{
    [SerializeReference] public BlackboardVariable<GameObject> Self;
    [SerializeReference] public BlackboardVariable<GameObject> Target;

    private AgentMovement agentMovement;
    private Transform targetTrm;

    protected override Status OnStart()
    {
        agentMovement = Self.Value.GetComponent<AgentBehavior>().Owner.GetModule<AgentMovement>();
        targetTrm = Target.Value.transform;
        return Status.Running;
    }

    protected override Status OnUpdate()
    {
        var targetDir = targetTrm.position - Self.Value.transform.parent.transform.position;
        targetDir.Normalize();
        
        agentMovement.Flip(targetDir);
        return Status.Success;
    }

    protected override void OnEnd()
    {
    }
}

