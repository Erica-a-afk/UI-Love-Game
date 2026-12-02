using System.Collections.Generic;
using _Members.All._GameModule;
using _Members.All._Interface;
using UnityEngine;

[RequireComponent(typeof(BoxCollider2D))]
public class Phase2ParticleWall : MonoBehaviour
{
    public int damage = 10;
    public float hitInterval = 0.3f;
    private Transform target;
    private BoxCollider2D area;
    private float nextHit;
    private readonly List<Collider2D> contacts = new();

    public void Init(Transform player, float width, float height)
    {
        target = player;
        area = GetComponent<BoxCollider2D>();
        area.isTrigger = true;
        area.size = new Vector2(width, height);
        area.offset = Vector2.up * height * 0.5f;
        nextHit = 0;
        foreach (var particles in GetComponentsInChildren<ParticleSystem>())
        {
            particles.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
            var main = particles.main;
            main.loop = true;
            main.simulationSpace = ParticleSystemSimulationSpace.Local;
            main.startLifetime = 0.8f;
            main.startSpeed = 0;
            main.startSize = width * 1.2f;
            main.maxParticles = 600;
            var emission = particles.emission;
            emission.rateOverTime = 250;
            var shape = particles.shape;
            shape.enabled = true;
            shape.shapeType = ParticleSystemShapeType.Box;
            shape.scale = new Vector3(width, 0.1f, 0.01f);
            var velocity = particles.velocityOverLifetime;
            velocity.enabled = true;
            velocity.space = ParticleSystemSimulationSpace.Local;
            velocity.x = 0;
            velocity.y = height / 0.8f;
            velocity.z = 0;
            particles.Play();
        }
    }

    private void Update()
    {
        if (!target || !area || !area.enabled || Time.time < nextHit) return;
        Physics2D.SyncTransforms();
        area.Overlap(new ContactFilter2D { useTriggers = true }, contacts);
        foreach (var contact in contacts)
        {
            if (!contact.transform.IsChildOf(target)) continue;
            var receiver = contact.GetComponentInParent<IDamageable>();
            if (receiver == null) continue;
            nextHit = Time.time + hitInterval;
            receiver.ApplyDamage(new DamageData(gameObject, damage));
            break;
        }
    }

    public void Stop()
    {
        if (area) area.enabled = false;
        foreach (var particles in GetComponentsInChildren<ParticleSystem>())
            particles.Stop(true, ParticleSystemStopBehavior.StopEmitting);
        Destroy(gameObject, 0.8f);
    }
}
