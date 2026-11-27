using System;
using _Members.LYW._01.Scripts.AgentParts;
using _Members.LYW._01.Scripts.Boss;
using DG.Tweening;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;
using _Members.LYW.TrojanMotionPolish;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "FormChange", story: "[BossController] / color : [Color] / mat : [Mat] / afterimage : [tf]", category: "Action", id: "044a8d39a55b02297870df97d2f2367e")]
public partial class FormChangeAction : Action
{
    [SerializeReference] public BlackboardVariable<BossController> bossController;
    [SerializeReference] public BlackboardVariable<Color> Color;
    [SerializeReference] public BlackboardVariable<Material> Mat;
    [SerializeReference] public BlackboardVariable<bool> Tf;

    private SpriteRenderer[] srs;
    
    protected override Status OnStart()
    {
        bossController.Value.GetComponent<TrojanBossMotionPolish>().SetTimeScale(1.85f);
        bossController.Value.GetModule<AgentRenderer>().afterImage = Tf;
        srs = bossController.Value.GetModule<AgentRenderer>().GetComponentsInChildren<SpriteRenderer>();
        Sequence seq = DOTween.Sequence();
        seq.AppendCallback(() =>
        {
            foreach (SpriteRenderer sr in srs)
            {
                sr.material = Mat.Value;
                DOTween.To(() => sr.color,
                    x => sr.color = x,
                    Color.Value,
                    0.75f
                );
            }
        });
        return Status.Success;
    }
}

