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
[NodeDescription(name: "SinglePathMultiSlash", story: "[Boss] use [SlashPrefab] with [Animation] in [ViewCamera] every [Interval] seconds", category: "Action", id: "c6ccb9a7cf5d332e67e8f2c3c40fc2e0")]
public partial class SinglePathMultiSlashAction : Action
{
    [SerializeReference] public BlackboardVariable<BossController> Boss = new();
    [SerializeReference] public BlackboardVariable<HashDataSO> Animation = new();
    [SerializeReference] public BlackboardVariable<GameObject> SlashPrefab = new();
    [SerializeReference] public BlackboardVariable<GameObject> ViewCamera = new();
    [SerializeReference] public BlackboardVariable<float> Interval = new(0.2f);

    private Animator animator;
    private Camera view;
    private int remaining;
    private float nextSpawn;
    private readonly List<GameObject> spawned = new();

    protected override Status OnStart()
    {
        view = ViewCamera.Value ? ViewCamera.Value.GetComponent<Camera>() : Camera.main;
        if (!Boss.Value || !Animation.Value || !SlashPrefab.Value || !view)
        {
            Debug.LogError("SinglePathMultiSlash: Boss, Animation, SlashPrefab, Camera를 확인하세요.");
            return Status.Failure;
        }
        var renderer = Boss.Value.GetModule<AgentRenderer>();
        if (!renderer || !renderer.anim)
        {
            Debug.LogError("Boss의 AgentRenderer와 Animator를 확인하세요.");
            return Status.Failure;
        }
        animator = renderer.anim;
        remaining = Random.Range(20, 26);
        spawned.Clear();
        Spawn();
        nextSpawn = Time.time + Mathf.Max(0.01f, Interval.Value);
        return Status.Running;
    }

    protected override Status OnUpdate()
    {
        if (remaining > 0 && Time.time >= nextSpawn)
        {
            Spawn();
            nextSpawn += Mathf.Max(0.01f, Interval.Value);
        }
        spawned.RemoveAll(item => !item);
        return remaining == 0 && spawned.Count == 0 ? Status.Success : Status.Running;
    }

    private void Spawn()
    {
        float depth = view.WorldToViewportPoint(Boss.Value.transform.position).z;
        Vector3 position = view.ViewportToWorldPoint(new Vector3(Random.Range(0.1f, 0.9f), Random.Range(0.1f, 0.9f), depth));
        spawned.Add(AttackSource.Spawn(SlashPrefab.Value, position, Quaternion.identity, Boss.Value.gameObject));
        remaining--;
        animator.Play(Animation.Value.HashValue, 0, 0f);
        animator.Update(0f);
    }

    protected override void OnEnd()
    {
        foreach (var item in spawned) if (item) UnityEngine.Object.Destroy(item);
        spawned.Clear();
    }
}
