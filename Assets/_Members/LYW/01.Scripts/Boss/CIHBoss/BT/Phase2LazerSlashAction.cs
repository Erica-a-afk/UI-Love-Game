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
[NodeDescription(name: "Phase2 LazerSlash", story: "[Boss] use LazerSlash in [ViewCamera] with [Animation] [FourSlash] [EightSlash] every [Interval] seconds", category: "Action", id: "8de540ee5f344b2e8dddf8af126d5d01")]
public partial class Phase2LazerSlashAction : Action
{
    [SerializeReference] public BlackboardVariable<BossController> Boss = new();
    [SerializeReference] public BlackboardVariable<GameObject> ViewCamera = new();
    [SerializeReference] public BlackboardVariable<HashDataSO> Animation = new();
    [SerializeReference] public BlackboardVariable<GameObject> FourSlash = new();
    [SerializeReference] public BlackboardVariable<GameObject> EightSlash = new();
    [SerializeReference] public BlackboardVariable<float> Interval = new(2f);

    private Animator animator;
    private Camera view;
    private int fourLeft, eightLeft;
    private float nextSpawn;
    private readonly List<GameObject> spawned = new();

    protected override Status OnStart()
    {
        view = ViewCamera.Value ? ViewCamera.Value.GetComponent<Camera>() : Camera.main;
        if (!Boss.Value || !view || !Animation.Value || !FourSlash.Value || !EightSlash.Value)
        {
            Debug.LogError("LazerSlash: Boss, Camera, Animation, FourSlash, EightSlash를 연결하세요.");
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
            Debug.LogError("Phase2 LazerSlash: Animation의 HashName이 Animator 상태 이름과 일치해야 합니다.");
            return Status.Failure;
        }
        fourLeft = Random.Range(4, 7);
        eightLeft = Random.Range(3, 6);
        spawned.Clear();
        Spawn();
        nextSpawn = Time.time + Mathf.Max(0.01f, Interval.Value);
        return Status.Running;
    }

    protected override Status OnUpdate()
    {
        if (!view) return Status.Failure;
        if (fourLeft + eightLeft > 0 && Time.time >= nextSpawn)
        {
            Spawn();
            nextSpawn = Time.time + Mathf.Max(0.01f, Interval.Value);
        }
        spawned.RemoveAll(item => !item);
        return fourLeft + eightLeft == 0 && spawned.Count == 0 ? Status.Success : Status.Running;
    }

    private void Spawn()
    {
        GameObject prefab;
        if (fourLeft > 0) { prefab = FourSlash.Value; fourLeft--; }
        else { prefab = EightSlash.Value; eightLeft--; }
        float depth = view.WorldToViewportPoint(Boss.Value.transform.position).z;
        Vector3 position = view.ViewportToWorldPoint(new Vector3(Random.Range(0.1f, 0.9f), Random.Range(0.1f, 0.9f), depth));
        spawned.Add(AttackSource.Spawn(prefab, position, Quaternion.identity, Boss.Value.gameObject));
        animator.Play(Animation.Value.HashValue, 0, 0f);
        animator.Update(0f);
    }

    protected override void OnEnd()
    {
        foreach (var item in spawned) if (item) UnityEngine.Object.Destroy(item);
        spawned.Clear();
    }
}
