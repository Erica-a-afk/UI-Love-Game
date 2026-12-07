using _Members.All._GameModule;
using System;
using System.Collections.Generic;
using _Members.LYW._01.Scripts.AgentParts;
using _Members.LYW._01.Scripts.Boss;
using DevLib.HashDataSystem;
using Unity.Behavior;
using Unity.Properties;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Random = UnityEngine.Random;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "VirusMeteor", story: "[Boss] rain [MeteorPrefab] near [Target] with [Animation] for [Duration] seconds every [Interval] in [ViewCamera] radius [Radius]", category: "Action", id: "38f0f203c29d2a677f227affb95ea150")]
public partial class VirusMeteorAction : Action
{
    [SerializeReference] public BlackboardVariable<BossController> Boss = new();
    [SerializeReference] public BlackboardVariable<GameObject> Target = new();
    [SerializeReference] public BlackboardVariable<HashDataSO> Animation = new();
    [SerializeReference] public BlackboardVariable<GameObject> MeteorPrefab = new();
    [SerializeReference] public BlackboardVariable<GameObject> ViewCamera = new();
    [SerializeReference] public BlackboardVariable<float> Duration = new(5f);
    [SerializeReference] public BlackboardVariable<float> Interval = new(0.1f);
    [SerializeReference] public BlackboardVariable<float> Radius = new(3f);

    private Animator animator;
    private Camera view;
    private float nextSpawn, endTime;
    private readonly List<GameObject> spawned = new();

    protected override Status OnStart()
    {
        view = ViewCamera.Value ? ViewCamera.Value.GetComponent<Camera>() : Camera.main;
        if (!Boss.Value || !Target.Value || !Animation.Value || !MeteorPrefab.Value || !view || Duration.Value <= 0)
        {
            Debug.LogError("VirusMeteor: Boss, Target, Animation, MeteorPrefab, Camera와 Duration을 확인하세요.");
            return Status.Failure;
        }
        var renderer = Boss.Value.GetModule<AgentRenderer>();
        if (!renderer || !renderer.anim)
        {
            Debug.LogError("Boss의 AgentRenderer와 Animator를 확인하세요.");
            return Status.Failure;
        }
        animator = renderer.anim;
        spawned.Clear();
        endTime = Time.time + Duration.Value;
        Spawn();
        nextSpawn = Time.time + Mathf.Max(0.01f, Interval.Value);
        animator.Play(Animation.Value.HashValue, 0, 0f);
        animator.Update(0f);
        return Status.Running;
    }

    protected override Status OnUpdate()
    {
        if (!Target.Value) return Status.Failure;
        if (Time.time < endTime)
        {
            if (Time.time >= nextSpawn)
            {
                Spawn();
                nextSpawn += Mathf.Max(0.01f, Interval.Value);
            }
            if (animator.GetCurrentAnimatorStateInfo(0).normalizedTime >= 1f)
                animator.Play(Animation.Value.HashValue, 0, 0f);
        }
        spawned.RemoveAll(item => !item);
        return Time.time >= endTime && spawned.Count == 0 ? Status.Success : Status.Running;
    }

    private void Spawn()
    {
        Vector3 landing = Target.Value.transform.position + (Vector3)(Random.insideUnitCircle * (Mathf.Max(0, Radius.Value) * 2f));
        Vector3 viewport = view.WorldToViewportPoint(landing);
        viewport.x = Mathf.Clamp01(viewport.x + Random.Range(-0.1f, 0.1f));
        viewport.y = 1.15f;
        Vector3 position = view.ViewportToWorldPoint(viewport);
        var item = AttackSource.Spawn(MeteorPrefab.Value, position, Quaternion.identity, Boss.Value.gameObject);
        // Continue past the aim point until the meteor is below the camera.
        Vector3 direction = view.WorldToViewportPoint(landing) - viewport;
        direction.y = Mathf.Min(direction.y, -0.01f);
        Vector3 exit = viewport + direction * ((-0.2f - viewport.y) / direction.y);
        item.GetComponent<_Members.LYW._01.Scripts.Projectiles.VirusMeteor>().Init(view.ViewportToWorldPoint(exit));
        spawned.Add(item);
    }

    protected override void OnEnd()
    {
        foreach (var item in spawned) if (item) UnityEngine.Object.Destroy(item);
        spawned.Clear();
    }
}
