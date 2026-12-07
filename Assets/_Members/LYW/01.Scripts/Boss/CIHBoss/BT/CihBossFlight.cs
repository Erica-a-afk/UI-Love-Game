using _Members.LYW._01.Scripts;
using _Members.LYW._01.Scripts.AgentParts;
using DevLib.HashDataSystem;
using Unity.Behavior;
using _Members.LYW._01.Scripts.Boss;
using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
[DefaultExecutionOrder(-40)]
public class CihBossFlight : MonoBehaviour
{
    public Transform target;
    public Camera viewCamera;
    public HashDataSO airAnimation;
    public HashDataSO landingAnimation;
    public LayerMask groundLayer = 1 << 6;
    public float moveSpeed = 2.5f;
    public float bobHeight = 0.18f;
    public float bobFrequency = 0.6f;
    public float landingSpeed = 4f;
    public Vector2 airHeight = new(0.55f, 0.85f);

    private enum FlightMode { Hold, Air, Landing, Grounded }
    private FlightMode mode;
    private Rigidbody2D body;
    private AgentRenderer renderer;
    private SpriteRenderer image;
    private AgentHealth health;
    private Collider2D bodyCollider;
    private float originalGravity, nextPointTime;
    private Vector2 airPosition, airVelocity, nextPoint, landingPosition;
    private int facing = 1;
    private BehaviorGraphAgent graph;
    private bool phaseTwo;
    public bool Landed => mode == FlightMode.Grounded;

    private void Awake()
    {
        body = GetComponent<Rigidbody2D>();
        renderer = GetComponentInChildren<AgentRenderer>();
        image = renderer.GetComponent<SpriteRenderer>();
        health = GetComponentInChildren<AgentHealth>();
        graph = GetComponentInChildren<BehaviorGraphAgent>();
        foreach (var collider in GetComponentsInChildren<Collider2D>())
        {
            if (collider.isTrigger || collider.attachedRigidbody != body) continue;
            bodyCollider = collider;
            break;
        }
        originalGravity = body.gravityScale;
        body.gravityScale = 0;
    }

    private void Update()
    {
        if (health && health.health != null && health.health.Value <= 0)
        {
            enabled = false;
            return;
        }
        FaceTarget();
        if (!phaseTwo && graph.isActiveAndEnabled && health.health.Value <= health.MaxHealth * 0.5f
            && graph.GetVariable<BehaviorGraph>("Phase2Graph", out var next) && next.Value)
        {
            var phaseTwoGraph = next.Value;
            graph.GetVariable<GameObject>("Target", out var player);
            var playerObject = player.Value;
            phaseTwo = true;
            Hold();
            graph.End();
            graph.Graph = phaseTwoGraph;
            graph.SetVariableValue("Self", graph.gameObject);
            graph.SetVariableValue<BossController>("BossController", GetComponent<BossController>());
            graph.SetVariableValue("Target", playerObject);
            graph.SetVariableValue("Agent Health", health);
            graph.SetVariableValue("BossState", BossState.Idle);
            graph.SetVariableValue("AlreadyChanged", true);
        }
    }

    private void FaceTarget()
    {
        if (!target || !renderer) return;
        float distance = target.position.x - body.position.x;
        if (Mathf.Abs(distance) > 0.01f) facing = distance > 0 ? 1 : -1;
        transform.rotation = Quaternion.Euler(0, facing > 0 ? 0 : 180, 0);
        // The movement module reads root.right; the R/L clips already contain the visual direction.
        renderer.transform.rotation = Quaternion.identity;
        renderer.anim.SetFloat("MoveX", facing);
    }

    public void BeginWander()
    {
        if (!viewCamera) viewCamera = Camera.main;
        body.gravityScale = 0;
        body.linearVelocity = Vector2.zero;
        mode = FlightMode.Air;
        float bob = Mathf.Sin(Time.time * bobFrequency * Mathf.PI * 2) * bobHeight;
        airPosition = body.position - Vector2.up * bob;
        airVelocity = Vector2.zero;
        nextPointTime = 0;
        renderer.anim.SetFloat("MoveY", 0);
        PlayAnimation(airAnimation);
    }

    public void Hold()
    {
        mode = FlightMode.Hold;
        body.linearVelocity = Vector2.zero;
    }

    public bool BeginLanding()
    {
        var ground = Physics2D.Raycast(body.position + Vector2.up * 0.1f, Vector2.down, 100f, groundLayer);
        if (!ground) return false;
        float feet = bodyCollider ? body.position.y - bodyCollider.bounds.min.y : 0;
        landingPosition = new Vector2(body.position.x, ground.point.y + feet + 0.03f);
        body.linearVelocity = Vector2.zero;
        mode = FlightMode.Landing;
        renderer.anim.SetFloat("MoveY", -1);
        if (landingAnimation) PlayAnimation(landingAnimation);
        return true;
    }

    public void PlayAnimation(HashDataSO animation)
    {
        renderer.anim.Play(animation.HashValue, 0, 0f);
        renderer.anim.Update(0f);
    }

    private void FixedUpdate()
    {
        Advance(Time.fixedDeltaTime);
    }

    private void Advance(float deltaTime)
    {
        if (mode == FlightMode.Hold) return;
        body.linearVelocity = Vector2.zero;
        if (mode == FlightMode.Air && viewCamera)
        {
            float depth = viewCamera.WorldToViewportPoint(transform.position).z;
            if (Time.time >= nextPointTime || Vector2.Distance(airPosition, nextPoint) < 0.2f)
            {
                nextPoint = viewCamera.ViewportToWorldPoint(new Vector3(Random.Range(0.1f, 0.9f), Random.Range(airHeight.x, airHeight.y), depth));
                nextPointTime = Time.time + Random.Range(2f, 3f);
            }
            airPosition = Vector2.SmoothDamp(airPosition, nextPoint, ref airVelocity, 0.6f, moveSpeed, deltaTime);
            Vector2 position = airPosition + Vector2.up * (Mathf.Sin(Time.time * bobFrequency * Mathf.PI * 2) * bobHeight);
            Vector2 min = viewCamera.ViewportToWorldPoint(new Vector3(0.05f, 0.05f, depth));
            Vector2 max = viewCamera.ViewportToWorldPoint(new Vector3(0.95f, 0.95f, depth));
            Vector2 extent = bodyCollider ? bodyCollider.bounds.extents : Vector2.zero;
            if (image) extent = Vector2.Max(extent, image.bounds.extents);
            min += extent;
            max -= extent;
            position.x = Mathf.Clamp(position.x, min.x, max.x);
            position.y = Mathf.Clamp(position.y, min.y, max.y);
            body.MovePosition(position);
        }
        else if (mode == FlightMode.Landing)
        {
            Vector2 position = Vector2.MoveTowards(body.position, landingPosition, landingSpeed * deltaTime);
            body.MovePosition(position);
            if (Vector2.Distance(position, landingPosition) < 0.01f) mode = FlightMode.Grounded;
        }
    }

    private void OnDisable()
    {
        if (!body) return;
        body.gravityScale = originalGravity;
        body.linearVelocity = Vector2.zero;
    }
}
