using System;
using _Members.All._Interface;
using _Members.LYG.Scripts.Agent.Module;
using DevLib.ModuleSystem;
using UnityEngine;

namespace _Members.LYG.Scripts.Agent.Player.Module
{
        public class PlayerRenderer : AbstractRenderer
        {
                private Vector3 _originScale;
                private Vector3 _originOwnerScale;

                public event Action<bool> ParryHandled;
                
                private Vector3 Scale
                {
                        get => new(_originScale.x, _originScale.y, Mathf.Abs(_originScale.z) * Dir);
                        set => _originScale = value;
                }
                private Vector3 OwnerScale
                {
                        get => new(_originOwnerScale.x,  _originOwnerScale.y, Mathf.Abs(_originOwnerScale.z) * Dir);
                        set => _originOwnerScale = value;
                }

                public override void Initialize(ModuleOwner owner)
                {
                        base.Initialize(owner);

                        Scale = transform.localScale;
                        OwnerScale = Owner.transform.localScale;
                }

                private void Update()
                {
                        transform.localScale = Scale;
                        Owner.transform.localScale = OwnerScale;
                }

                public void ParryHandleTrue()
                {
                        ParryHandled?.Invoke(true);
                }

                public void ParryHandleFalse()
                {
                        ParryHandled?.Invoke(false);
                }
        }
}