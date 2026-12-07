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
[NodeDescription(name: "LazerSlash", story: "[Boss] use LazerSlash in [ViewCamera] with [Animation] [FourSlash] [SixSlash] every [Interval] seconds", category: "Action", id: "983a8610cdc4a7c6f764efd5e8c7dee4")]
public partial class LazerSlashAction : Action
{
    [SerializeReference] public BlackboardVariable<BossController> Boss = new();
    [SerializeReference] public BlackboardVariable<GameObject> ViewCamera = new();
    [SerializeReference] public BlackboardVariable<HashDataSO> Animation = new();
    [SerializeReference] public BlackboardVariable<GameObject> FourSlash = new();
    [SerializeReference] public BlackboardVariable<GameObject> SixSlash = new();
    [SerializeReference] public BlackboardVariable<float> Interval = new(2f);

    private Animator animator;
    private Camera view;
    private int fourLeft, sixLeft;
    private float nextSpawn;
    private readonly List<GameObject> spawned = new();

    protected override Status OnStart()
    {
        view = ViewCamera.Value ? ViewCamera.Value.GetComponent<Camera>() : Camera.main;
        if (!Boss.Value || !view || !Animation.Value || !FourSlash.Value || !SixSlash.Value)
        {
            Debug.LogError("LazerSlash: Boss, Camera, Animation, FourSlash, SixSlash를 연결하세요.");
            return Status.Failure;
        }
        var renderer = Boss.Value.GetModule<AgentRenderer>();
        if (!renderer || !renderer.anim)
        {
            Debug.LogError("Boss의 AgentRenderer와 Animator를 확인하세요.");
            return Status.Failure;
        }
        animator = renderer.anim;
        fourLeft = Random.Range(4, 7);
        sixLeft = Random.Range(3, 6);
        spawned.Clear();
        Spawn();
        nextSpawn = Time.time + Mathf.Max(0.01f, Interval.Value);
        return Status.Running;
    }

    protected override Status OnUpdate()
    {
        if (!view) return Status.Failure;
        if (fourLeft + sixLeft > 0 && Time.time >= nextSpawn)
        {
            Spawn();
            nextSpawn = Time.time + Mathf.Max(0.01f, Interval.Value);
        }
        spawned.RemoveAll(item => !item);
        return fourLeft + sixLeft == 0 && spawned.Count == 0 ? Status.Success : Status.Running;
    }

    private void Spawn()
    {
        GameObject prefab;
        if (fourLeft > 0) { prefab = FourSlash.Value; fourLeft--; }
        else { prefab = SixSlash.Value; sixLeft--; }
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
