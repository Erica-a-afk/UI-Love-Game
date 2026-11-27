using _Members.LYW._01.Scripts;
using System;
using Unity.Behavior;
using UnityEngine;

[Serializable, Unity.Properties.GeneratePropertyBag]
[Condition(name: "CompareValue", story: "[Health] <= [Float] && ![AlreadyChanged]", category: "Conditions", id: "ee819fe6e9ad43ebff3a45cabe4eaacb")]
public partial class CompareValueCondition : Condition
{
    [SerializeReference] public BlackboardVariable<AgentHealth> Health;
    [SerializeReference] public BlackboardVariable<float> Float;
    [SerializeReference] public BlackboardVariable<bool> AlreadyChanged;

    public override bool IsTrue()
    {
        if (AlreadyChanged.Value)
            return false;
        
        if (Mathf.Clamp01((float)Health.Value.health.Value / Health.Value.MaxHealth) <= Float.Value)
        {
            AlreadyChanged.Value = true;
            return true;
        }
        return false;
    }

    public override void OnStart()
    {
    }

    public override void OnEnd()
    {
    }
}
