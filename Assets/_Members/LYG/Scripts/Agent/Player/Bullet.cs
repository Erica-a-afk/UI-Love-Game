using System;
using DevLib.ModuleSystem;
using UnityEngine;

namespace _Members.LYG.Scripts.Agent.Player
{
        public class Bullet : ModuleOwner
        {
                [SerializeField] private float duration;
                [SerializeField] private float speed;

                private float curTime;
                
                public Rigidbody2D Rigidbody { get; private set; }

                protected override void InitializeModules()
                {
                        base.InitializeModules();

                        Rigidbody = GetComponent<Rigidbody2D>();
                        curTime = 0;
                }

                private void Update()
                {
                        curTime += Time.deltaTime;
                        
                        if(curTime > duration)
                                Destroy(gameObject);
                }

                private void FixedUpdate()
                {
                        Rigidbody.linearVelocity = transform.right * speed;
                }
        }
}