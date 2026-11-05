using System;
using _Members.LYW._01.Scripts;
using _Members.LYW._01.Scripts.Boss;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;
using Unity.VisualScripting;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "Chase", story: "[Self] chase [Target] while out [Range]", category: "Action", id: "c83a48fcffd0ad24971221aef73e6aab")]
public partial class ChaseAction : Action
{
    [SerializeReference] public BlackboardVariable<GameObject> Self;
    [SerializeReference] public BlackboardVariable<GameObject> Target;
    [SerializeReference] public BlackboardVariable<float> Range;

    private BossController _bossController;
    private GameObject target;
    private AgentMovement _agentMovement;
    
    protected override Status OnStart()
    {
        target = Target.Value;
        _bossController = Self.Value.GetComponentInParent<BossController>();
        _agentMovement = _bossController.GetModule<AgentMovement>();
        return Status.Running;
    }

    protected override Status OnUpdate()
    {
        if (Vector2.Distance(target.transform.position, _bossController.transform.position) < Range)
        {
            return Status.Success;
        }
        
        Vector2 moveDir = (target.transform.position - _bossController.transform.position);
        
        _agentMovement.MoveToX(6f, moveDir);
        return Status.Running;
    }

    protected override void OnEnd()
    {
        _agentMovement.StopAll();
    }
}

