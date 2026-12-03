using System;
using System.Collections.Generic;
using _Members.All._GameModule;
using _Members.All._Interface;
using _Members.LYW._01.Scripts.AgentParts;
using _Members.LYW._01.Scripts.Boss;
using DevLib.HashDataSystem;
using LYW.SkywardBeamFX;
using Unity.Behavior;
using Unity.Properties;
using UnityEngine;
using Action = Unity.Behavior.Action;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "Phase2 Destruction Beam", story: "[Boss] fire [BeamPrefab] toward [Target] with [Animation] damage [Damage]", category: "Action", id: "8de540ee5f344b2e8dddf8af126d5d04")]
public partial class Phase2BeamAction : Action
{
    [SerializeReference] public BlackboardVariable<BossController> Boss = new();
    [SerializeReference] public BlackboardVariable<GameObject> Target = new();
    [SerializeReference] public BlackboardVariable<HashDataSO> Animation = new();
    [SerializeReference] public BlackboardVariable<GameObject> BeamPrefab = new();
    [SerializeReference] public BlackboardVariable<int> Damage = new(10);
    private SkywardBeamEffect beam;
    private SkywardBeamHitbox hitbox;
    private float nextHit;
    private readonly List<Collider2D> contacts = new();

    protected override Status OnStart()
    {
        if (!Boss.Value || !Target.Value || !Animation.Value || !BeamPrefab.Value) return Status.Failure;
        var renderer = Boss.Value.GetModule<AgentRenderer>();
        if (!renderer || !renderer.anim) return Status.Failure;
        if (!renderer.anim.HasState(0, Animation.Value.HashValue))
        {
            Debug.LogError("Phase2 Beam: Animation의 HashName을 확인하세요.");
            return Status.Failure;
        }
        Vector3 origin = Boss.Value.transform.position + Vector3.up * 0.5f;
        var targetCollider = Target.Value.GetComponentInChildren<Collider2D>();
        Vector3 aim = targetCollider ? targetCollider.bounds.center : Target.Value.transform.position;
        Vector2 direction = aim - origin;
        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg - 90;
        var item = UnityEngine.Object.Instantiate(BeamPrefab.Value, origin, Quaternion.Euler(0, 0, angle));
        beam = item.GetComponent<SkywardBeamEffect>();
        hitbox = item.GetComponent<SkywardBeamHitbox>();
        // Keep the existing beam shape, but apply damage only to this action's player target.
        hitbox.playerLayer = 0;
        nextHit = 0;
        renderer.anim.Play(Animation.Value.HashValue, 0, 0f);
        renderer.anim.Update(0f);
        beam.Play();
        return Status.Running;
    }

    protected override Status OnUpdate()
    {
        if (!beam) return Status.Failure;
        if (!beam.IsPlaying) return Status.Success;
        if (!Target.Value || !hitbox.area.enabled || beam.ShotAge < 0 || Time.time < nextHit) return Status.Running;
        Physics2D.SyncTransforms();
        hitbox.area.Overlap(new ContactFilter2D { useTriggers = true }, contacts);
        foreach (var contact in contacts)
        {
            if (!contact.transform.IsChildOf(Target.Value.transform)) continue;
            var receiver = contact.GetComponentInParent<IDamageable>();
            if (receiver == null) continue;
            nextHit = Time.time + hitbox.hitInterval;
            receiver.ApplyDamage(new DamageData(Boss.Value.gameObject, Damage.Value));
            break;
        }
        return Status.Running;
    }

    protected override void OnEnd()
    {
        if (beam) UnityEngine.Object.Destroy(beam.gameObject);
    }
}
