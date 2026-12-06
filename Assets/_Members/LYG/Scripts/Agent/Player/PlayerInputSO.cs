using System;
using UnityEngine;
using UnityEngine.InputSystem;

namespace _Members.LYG.Scripts.Agent.Player
{
        [CreateAssetMenu(fileName = "Player Input SO", menuName = "Player/InputSystem/Player Input SO", order = 0)]
        public class PlayerInputSO : ScriptableObject, Controls.IPlayerActions
        {
                public Controls Controls { get; private set; }
                public Vector2 MoveDir { get; private set; }
                public Vector2 LastMoveDir { get; private set; }
                public Camera Cam { get; private set; }
                public bool IsLookHeld { get; private set; }
                
                public void OnMove(InputAction.CallbackContext context)
                {
                        MoveDir = context.ReadValue<Vector2>();
                        LastMoveDir = MoveDir != Vector2.zero ? MoveDir : LastMoveDir;
                        OnMoveHandled?.Invoke();
                }

                public void OnAttack(InputAction.CallbackContext context)
                {
                        if (context.started)
                                OnAttackHandled?.Invoke();
                }

                public void OnLook(InputAction.CallbackContext context)
                {
                        if (context.started)
                        {
                                IsLookHeld = true;
                                StartOnLookHandled?.Invoke();
                        }
                        if (context.canceled)
                        {
                                IsLookHeld = false;
                                EndOnLookHandled?.Invoke();
                        }
                }
                public void OnInteract(InputAction.CallbackContext context)
                {
                        if (context.started)
                                OnInteractHandled?.Invoke();
                }

                public void OnJump(InputAction.CallbackContext context)
                {
                        if (context.started)
                                OnJumpHandled?.Invoke();
                }

                public void OnDash(InputAction.CallbackContext context)
                {
                        if (context.started)
                                OnDashHandled?.Invoke();
                }

                public void OnQSkill(InputAction.CallbackContext context)
                {
                        if (context.started)
                                StartOnQSkillHandled?.Invoke();
                        if (context.canceled)
                                EndOnQSkillHandled?.Invoke();
                }

                public void OnESkill(InputAction.CallbackContext context)
                {
                        if (context.started)
                                StartOnESkillHandled?.Invoke();
                        if (context.canceled)
                                EndOnESkillHandled?.Invoke();
                }

                public void OnRotate(InputAction.CallbackContext context)
                {
                        if (context.started)
                                OnRotateHandled?.Invoke();
                }

                public void SetEnable()
                {
                        ClearSubscription();

                        if (Controls == null || Controls.asset == null)
                        {
                                Controls = new Controls();
                                Controls.Player.SetCallbacks(this);
                        }

                        if (Cam == null)
                                Cam = Camera.main;

                        Play();
                }

                public void SetDisable()
                {
                        ClearSubscription();

                        if (Controls == null)
                                return;

                        Stop();
                }

                public void Stop()
                {
                        IsLookHeld = false;
                        Controls.Player.Disable();
                }

                public void Play()
                {
                        Controls.Player.Enable();
                }

                private void ClearSubscription()
                {
                        IsLookHeld = false;
                        OnMoveHandled = null;

                        OnAttackHandled = null;

                        StartOnLookHandled = null;

                        EndOnLookHandled = null;

                        OnInteractHandled = null;

                        OnJumpHandled = null;

                        OnDashHandled = null;

                        StartOnQSkillHandled = null;
                        EndOnQSkillHandled = null;

                        StartOnESkillHandled = null;
                        EndOnESkillHandled = null;

                        OnRotateHandled = null;
                }

                public Vector2 GetWorldMousePosition()
                {
                        return TryGetWorldMousePosition(0f, out var position) ? (Vector2)position : Vector2.zero;
                }

                public bool TryGetWorldMousePosition(float worldZ, out Vector3 position)
                {
                        position = default;
                        if (Cam == null)
                                Cam = Camera.main;
                        if (Cam == null || Mouse.current == null)
                                return false;
                        Ray ray = Cam.ScreenPointToRay(Mouse.current.position.ReadValue());
                        var plane = new Plane(Vector3.forward, new Vector3(0f, 0f, worldZ));
                        if (!plane.Raycast(ray, out float distance))
                                return false;
                        position = ray.GetPoint(distance);
                        return true;
                }
                #region Event Region

                public event Action OnMoveHandled;

                public event Action OnAttackHandled;

                public event Action StartOnLookHandled;
                public event Action EndOnLookHandled;

                public event Action OnInteractHandled;

                public event Action OnJumpHandled;

                public event Action OnDashHandled;

                public event Action StartOnQSkillHandled;
                public event Action EndOnQSkillHandled;

                public event Action StartOnESkillHandled;
                public event Action EndOnESkillHandled;

                public event Action OnRotateHandled;

                #endregion
        }
}