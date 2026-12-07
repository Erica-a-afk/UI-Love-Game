using System;
using System.Collections.Generic;
using _Members.LYW._01.Scripts.AgentParts;
using _Members.LYW._01.Scripts.Boss;
using DevLib.HashDataSystem;
using Unity.Behavior;
using Unity.Properties;
using UnityEngine;
using Action = Unity.Behavior.Action;

using _Members.All._GameModule;
using _Members.All._Interface;
using LYW.ScreenSlashFX;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "SpaceStrike", story: "[Boss] cut screen through [Target] using [ScreenSlash] in [ViewCamera] damage [Damage] width [HitWidth]", category: "Action", id: "3d394867dd828754ddf8f64f5387a97a")]
public partial class SpaceStrikeAction : Action
{
    [SerializeReference] public BlackboardVariable<BossController> Boss = new();
    [SerializeReference] public BlackboardVariable<GameObject> Target = new();
    [SerializeReference] public BlackboardVariable<ScreenSlashEffect> ScreenSlash = new();
    [SerializeReference] public BlackboardVariable<GameObject> ViewCamera = new();
    [SerializeReference] public BlackboardVariable<int> Damage = new(10);
    [SerializeReference] public BlackboardVariable<float> HitWidth = new(0.35f);

    private Camera view;
    private bool started, hit;
    private ScreenSlashEffect effect;
    private bool ownsEffect;
    private readonly List<Collider2D> contacts = new();
    private readonly HashSet<IDamageable> damaged = new();

    protected override Status OnStart()
    {
        view = ViewCamera.Value ? ViewCamera.Value.GetComponent<Camera>() : Camera.main;
        if (!Boss.Value || !Target.Value || !ScreenSlash.Value || !view)
        {
            Debug.LogError("SpaceStrike: Boss, Target, ScreenSlash, Camera를확인하세요.");
            return Status.Failure;
        }
        effect = ScreenSlash.Value;
        ownsEffect = !effect.gameObject.scene.IsValid();
        if (ownsEffect) effect = UnityEngine.Object.Instantiate(effect.gameObject).GetComponent<ScreenSlashEffect>();
        if (!effect.isActiveAndEnabled) return Status.Failure;
        var collider = Target.Value.GetComponent<Collider2D>();
        if (!collider) collider = Target.Value.GetComponentInChildren<Collider2D>();
        Vector3 center = collider ? collider.bounds.center : Target.Value.transform.position;
        Vector3 screen = view.WorldToScreenPoint(center);
        effect.cutPosition = new Vector2(screen.x / Screen.width, screen.y / Screen.height);
        started = hit = false;
        damaged.Clear();
        effect.OnImpact += Hit;
        effect.PlaySlash();
        return Status.Running;
    }

    protected override Status OnUpdate()
    {
        if (!effect || !effect.isActiveAndEnabled) return Status.Failure;
        if (effect.IsPlaying) started = true;
        return started && !effect.IsPlaying ? Status.Success : Status.Running;
    }

    private void Hit()
    {
        if (hit || !Target.Value) return;
        hit = true;
        Vector2 center = new Vector2(effect.cutPosition.x * Screen.width, effect.cutPosition.y * Screen.height);
        float radians = effect.angle * Mathf.Deg2Rad;
        Vector2 direction = new Vector2(Mathf.Cos(radians), Mathf.Sin(radians));
        // Intersect the visible cut with the screen edges before projecting into world space.
        float from = float.NegativeInfinity, to = float.PositiveInfinity;
        for (int axis = 0; axis < 2; axis++)
        {
            if (Mathf.Abs(direction[axis]) < 0.0001f) continue;
            float limit = axis == 0 ? Screen.width : Screen.height;
            float a = -center[axis] / direction[axis], b = (limit - center[axis]) / direction[axis];
            from = Mathf.Max(from, Mathf.Min(a, b));
            to = Mathf.Min(to, Mathf.Max(a, b));
        }
        float depth = view.WorldToScreenPoint(Target.Value.transform.position).z;
        Vector2 start = view.ScreenToWorldPoint(new Vector3(center.x + direction.x * from, center.y + direction.y * from, depth));
        Vector2 end = view.ScreenToWorldPoint(new Vector3(center.x + direction.x * to, center.y + direction.y * to, depth));
        Vector2 delta = end - start;
        var filter = new ContactFilter2D { useTriggers = true };
        Physics2D.SyncTransforms();
        Physics2D.OverlapCapsule((start + end) * 0.5f, new Vector2(delta.magnitude, Mathf.Max(0.01f, HitWidth.Value)), CapsuleDirection2D.Horizontal,
            Mathf.Atan2(delta.y, delta.x) * Mathf.Rad2Deg, filter, contacts);
        foreach (var contact in contacts)
        {
            if (!contact.transform.IsChildOf(Target.Value.transform)) continue;
            var receiver = contact.GetComponentInParent<IDamageable>();
            if (receiver != null && damaged.Add(receiver))
                receiver.ApplyDamage(new DamageData(Boss.Value.gameObject, Damage.Value));
        }
    }

    protected override void OnEnd()
    {
        if (effect)
        {
            effect.OnImpact -= Hit;
            effect.Stop();
            if (ownsEffect) UnityEngine.Object.Destroy(effect.gameObject);
        }
        effect = null;
    }
}
