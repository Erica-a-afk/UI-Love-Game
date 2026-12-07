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
[NodeDescription(name: "Phase2 VirusMeteor", story: "[Boss] rain [MeteorPrefab] near [Target] with [Animation] for [Duration] seconds every [Interval] in [ViewCamera] speed [Speed]", category: "Action", id: "8de540ee5f344b2e8dddf8af126d5d02")]
public partial class Phase2VirusMeteorAction : Action
{
    [SerializeReference] public BlackboardVariable<BossController> Boss = new();
    [SerializeReference] public BlackboardVariable<GameObject> Target = new();
    [SerializeReference] public BlackboardVariable<HashDataSO> Animation = new();
    [SerializeReference] public BlackboardVariable<GameObject> MeteorPrefab = new();
    [SerializeReference] public BlackboardVariable<GameObject> ViewCamera = new();
    [SerializeReference] public BlackboardVariable<float> Duration = new(5f);
    [SerializeReference] public BlackboardVariable<float> Interval = new(0.1f);
    [SerializeReference] public BlackboardVariable<float> Speed = new(14f);

    private Animator animator;
    private Camera view;
    private float nextSpawn, endTime;
    private readonly List<Phase2VirusMeteor> spawned = new();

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
        if (!animator.HasState(0, Animation.Value.HashValue))
        {
            Debug.LogError("Phase2 VirusMeteor: Animation의 HashName이 Animator 상태 이름과 일치해야 합니다.");
            return Status.Failure;
        }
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
        Vector3 playerPoint = view.WorldToViewportPoint(Target.Value.transform.position);
        float depth = playerPoint.z;
        float stopHeight = Random.Range(Mathf.Clamp01(playerPoint.y), 1f);
        Vector3 position = view.ViewportToWorldPoint(new Vector3(Random.Range(0.03f, 0.97f), 1.15f, depth));
        var meteor = AttackSource.Spawn(MeteorPrefab.Value, position, Quaternion.identity, Boss.Value.gameObject).GetComponent<Phase2VirusMeteor>();
        meteor.Init(view, Target.Value.transform, Vector2.down * Mathf.Max(0.1f, Speed.Value), true,
            stopHeight, spawned);
    }

    protected override void OnEnd()
    {
        foreach (var item in spawned) if (item) UnityEngine.Object.Destroy(item.gameObject);
        spawned.Clear();
    }
}
