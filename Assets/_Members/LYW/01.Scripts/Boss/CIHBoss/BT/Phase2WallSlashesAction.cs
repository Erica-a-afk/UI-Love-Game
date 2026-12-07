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
[NodeDescription(name: "Phase2 Wall Slashes", story: "[Boss] use [SlashPrefab] with [Animation] around [Target] between [WallBounds] closing to [FinalHalfWidth] in [CloseTime] seconds using [WallPrefab] in [ViewCamera] every [Interval]", category: "Action", id: "8de540ee5f344b2e8dddf8af126d5d03")]
public partial class Phase2WallSlashesAction : Action
{
    [SerializeReference] public BlackboardVariable<BossController> Boss = new();
    [SerializeReference] public BlackboardVariable<GameObject> Target = new();
    [SerializeReference] public BlackboardVariable<HashDataSO> Animation = new();
    [SerializeReference] public BlackboardVariable<GameObject> SlashPrefab = new();
    [SerializeReference] public BlackboardVariable<GameObject> WallPrefab = new();
    [SerializeReference] public BlackboardVariable<GameObject> ViewCamera = new();
    [SerializeReference] public BlackboardVariable<Vector2> WallBounds = new(new Vector2(-10, 10));
    [SerializeReference] public BlackboardVariable<float> FinalHalfWidth = new(2.5f);
    [SerializeReference] public BlackboardVariable<float> CloseTime = new(6f);
    [SerializeReference] public BlackboardVariable<float> Interval = new(0.2f);

    private Camera view;
    private Animator animator;
    private Phase2ParticleWall left, right;
    private float startTime, nextSpawn, startLeft, startRight;
    private int remaining;
    private readonly List<GameObject> spawned = new();

    protected override Status OnStart()
    {
        view = ViewCamera.Value ? ViewCamera.Value.GetComponent<Camera>() : Camera.main;
        if (!Boss.Value || !Target.Value || !Animation.Value || !SlashPrefab.Value || !WallPrefab.Value || !view)
            return Status.Failure;
        var renderer = Boss.Value.GetModule<AgentRenderer>();
        if (!renderer || !renderer.anim) return Status.Failure;
        animator = renderer.anim;
        if (!animator.HasState(0, Animation.Value.HashValue))
        {
            Debug.LogError("Phase2 Wall Slashes: Animation의 HashName을 확인하세요.");
            return Status.Failure;
        }
        startLeft = Mathf.Min(WallBounds.Value.x, WallBounds.Value.y);
        startRight = Mathf.Max(WallBounds.Value.x, WallBounds.Value.y);
        if (startRight - startLeft < 1f) return Status.Failure;
        float depth = view.WorldToViewportPoint(Target.Value.transform.position).z;
        float floor = view.ViewportToWorldPoint(new Vector3(0.5f, -0.1f, depth)).y;
        float height = view.ViewportToWorldPoint(new Vector3(0.5f, 1.2f, depth)).y - floor;
        left = AttackSource.Spawn(WallPrefab.Value, new Vector3(startLeft, floor, 0), Quaternion.identity, Boss.Value.gameObject).GetComponent<Phase2ParticleWall>();
        right = AttackSource.Spawn(WallPrefab.Value, new Vector3(startRight, floor, 0), Quaternion.identity, Boss.Value.gameObject).GetComponent<Phase2ParticleWall>();
        left.Init(Target.Value.transform, 0.7f, height);
        right.Init(Target.Value.transform, 0.7f, height);
        remaining = Random.Range(20, 26);
        startTime = Time.time;
        spawned.Clear();
        Spawn();
        nextSpawn = Time.time + Mathf.Max(0.01f, Interval.Value);
        return Status.Running;
    }

    protected override Status OnUpdate()
    {
        if (!left || !right) return Status.Failure;
        float progress = Mathf.Clamp01((Time.time - startTime) / Mathf.Max(0.01f, CloseTime.Value));
        float center = (startLeft + startRight) * 0.5f;
        float halfWidth = Mathf.Clamp(FinalHalfWidth.Value, 0.5f, (startRight - startLeft) * 0.5f);
        left.transform.position = new Vector3(Mathf.Lerp(startLeft, center - halfWidth, progress), left.transform.position.y, 0);
        right.transform.position = new Vector3(Mathf.Lerp(startRight, center + halfWidth, progress), right.transform.position.y, 0);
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
        float min = left.transform.position.x + 0.5f;
        float max = right.transform.position.x - 0.5f;
        position.x = Mathf.Clamp(position.x, min, max);
        spawned.Add(AttackSource.Spawn(SlashPrefab.Value, position, Quaternion.identity, Boss.Value.gameObject));
        remaining--;
        animator.Play(Animation.Value.HashValue, 0, 0f);
        animator.Update(0f);
    }

    protected override void OnEnd()
    {
        if (left) left.Stop();
        if (right) right.Stop();
        foreach (var item in spawned) if (item) UnityEngine.Object.Destroy(item);
        spawned.Clear();
    }
}
