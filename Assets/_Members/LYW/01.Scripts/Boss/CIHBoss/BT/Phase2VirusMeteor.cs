using System.Collections.Generic;
using _Members.All._GameModule;
using _Members.All._Interface;
using UnityEngine;

public class Phase2VirusMeteor : MonoBehaviour
{
    public int damage = 10;
    public float pauseTime = 0.35f;
    private Camera view;
    private Transform target;
    private Vector2 velocity;
    private Vector3 startPosition, stopPosition;
    private float fallTime, age;
    private bool split, hit;
    private List<Phase2VirusMeteor> active;

    public void Init(Camera camera, Transform player, Vector2 speed, bool canSplit,
        float height, List<Phase2VirusMeteor> meteors)
    {
        view = camera;
        target = player;
        velocity = speed;
        split = canSplit;
        active = meteors;
        age = 0;
        hit = false;
        startPosition = transform.position;
        Vector3 point = view.WorldToViewportPoint(startPosition);
        point.y = height;
        stopPosition = view.ViewportToWorldPoint(point);
        // Quadratic ease-out starts at the requested speed and reaches zero at the stop point.
        fallTime = Mathf.Max(0.1f, 2f * Vector3.Distance(startPosition, stopPosition) / Mathf.Max(0.1f, speed.magnitude));
        active.Add(this);
    }

    private void Update() => Advance(Time.deltaTime);

    private void Advance(float deltaTime)
    {
        if (!view) return;
        age += deltaTime;
        if (split)
        {
            float t = Mathf.Clamp01(age / fallTime);
            transform.position = Vector3.Lerp(startPosition, stopPosition, 1f - (1f - t) * (1f - t));
            if (age >= fallTime + pauseTime)
            {
                Split();
                return;
            }
        }
        else
        {
            transform.position += (Vector3)(velocity * deltaTime);
        }
        Vector3 point = view.WorldToViewportPoint(transform.position);
        if (point.x < -0.3f || point.x > 1.3f || point.y < -0.3f || point.y > 1.3f || age > 8f)
            Destroy(gameObject);
    }

    private void Split()
    {
        split = false;
        Vector2[] directions = { Vector2.up, Vector2.right, Vector2.down, Vector2.left };
        foreach (Vector2 direction in directions)
        {
            float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg + 90f;
            var small = Instantiate(this, transform.position, Quaternion.Euler(0, 0, angle));
            small.transform.localScale = transform.localScale * 0.45f;
            small.Init(view, target, direction * velocity.magnitude * 1.2f, false, 0.5f, active);
        }
        Destroy(gameObject);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (hit || !target || !other.transform.IsChildOf(target)) return;
        var receiver = other.GetComponentInParent<IDamageable>();
        if (receiver == null) return;
        hit = true;
        receiver.ApplyDamage(new DamageData(gameObject, damage));
    }
}
