using System;
using _Members.LYW._01.Scripts;
using _Members.LYW._01.Scripts.AgentParts;
using _Members.LYW._01.Scripts.Boss;
using _Members.LYW._01.Scripts.Boss.TrojanHorseBoss;
using _Members.LYW.KnightSpriteAnimations;
using DevLib.HashDataSystem;
using DevLib.ModuleSystem;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "FaceTarget", story: "[Self] face [Target] anim : [Anim]", category: "Action", id: "9de1e3aee203efb8b987760ddf1a9e6e")]
public partial class FaceTargetAction : Action
{
    [SerializeReference] public BlackboardVariable<GameObject> Self;
    [SerializeReference] public BlackboardVariable<GameObject> Target;
    [SerializeReference] public BlackboardVariable<HashDataSO> Anim;

    private AgentMovement agentMovement;
    private AgentRenderer agentRenderer;
    private Transform targetTrm;

    private Vector2 face;
    private Status curState = Status.Running;
    
    protected override Status OnStart()
    {
        agentMovement = Self.Value.GetComponent<AgentBehavior>().Owner.GetModule<AgentMovement>();
        agentRenderer = Self.Value.GetComponent<AgentBehavior>().Owner.GetModule<AgentRenderer>();
        
        agentRenderer.OnAnimationEnd += OnAnimationEnd;
        
        targetTrm = Target.Value.transform;
        return Status.Running;
    }

    protected override Status OnUpdate()
    {
        var targetDir = targetTrm.position - Self.Value.transform.parent.transform.position;
        face = targetDir.normalized;
        
        if (Self.Value.gameObject.transform.parent.TryGetComponent<TrojanHorseBossController>(out var trojan))
        {
            if (trojan.Facing == (face.x < 0 ? -1 : 1))
                return Status.Success;
        }

        if (Anim == null || Anim.Value == null)
        {
            agentMovement.Flip(face);
            curState = Status.Success;
        }
        else
        {
            agentRenderer.PlayAnimation(Anim.Value.HashValue);
        }

        return curState;
    }

    private void OnAnimationEnd()
    {
        Self.Value.GetComponentInParent<TrojanHorseBossController>().SetFacing(face.x < 0 ? -1 : 1);
        curState = Status.Success;
    }
    
    protected override void OnEnd()
    {
        curState = Status.Running;
        agentRenderer.OnAnimationEnd -= OnAnimationEnd;
    }
}

