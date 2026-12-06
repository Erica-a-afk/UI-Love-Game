using System;
using System.Linq;
using _Members.LYG.Scripts.Agent.Player.Interactable;
using DevLib.ModuleSystem;
using UnityEngine;

namespace _Members.LYG.Scripts.Agent.Player.Module
{
        public class PlayerInteractModule: MonoModule
        {
                [SerializeField] private float overlapSize;

                private IInteractable _interactable;

                private void Update()
                {
                        FindInteractable();
                }

                public void Interact()
                {
                        _interactable?.Interact();
                }

                private void FindInteractable()
                {
                        var hits = Physics2D.OverlapCircleAll(transform.position, overlapSize);

                        IInteractable closest = null;
                        float dis = float.PositiveInfinity;
                        Vector2 origin = transform.position;

                        foreach (var h in hits)
                        {
                                if (!h.TryGetComponent<IInteractable>(out var interactable))
                                        continue;

                                float currentDis = ((Vector2)h.transform.position - origin).sqrMagnitude;

                                if (currentDis < dis)
                                {
                                        dis = currentDis;
                                        closest = interactable;
                                }
                        }

                        if (Equals(_interactable, closest))
                                return;
                        
                        _interactable?.Hide();
                        _interactable = closest;
                        _interactable?.Show();
                }
                
                #if UNITY_EDITOR
                private void OnDrawGizmos()
                {
                        Gizmos.color = Color.greenYellow;
                        Gizmos.DrawWireSphere(transform.position, overlapSize);
                }
#endif
        }
}