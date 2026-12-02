using System;
using _Members.LYG.Scripts.Agent.Player;
using _Members.LYG.Scripts.Agent.Player.Module;
using _Members.LYG.Scripts.Agent.Player.SkillActions;
using UnityEngine;

namespace _Members.LYG.UI
{
        public sealed class HologramSkillHUD : MonoBehaviour
        {
                [SerializeField] private PlayerSkillModule skillModule;
                [SerializeField] private HologramSkillSlot qSlot;
                [SerializeField] private HologramSkillSlot eSlot;

                private PlayerSkillModule _boundModule;
                private SlotBinding _qBinding;
                private SlotBinding _eBinding;

                private void Start()
                {
                        ResolveSource();
                }

                private void OnDisable()
                {
                        if (_boundModule != null)
                                _boundModule.SkillSetChanged -= RefreshSkillSet;
                        _boundModule = null;
                        DisposeBindings();
                }

                private void LateUpdate()
                {
                        ResolveSource();
                        
                        _qBinding?.RefreshCharge();
                        _eBinding?.RefreshCharge();
                }

                private void ResolveSource()
                {
                        PlayerSkillModule source = skillModule;

                        if (source == null && PlayerManager.Player != null)
                                source = PlayerManager.Player.Skill;

                        if (ReferenceEquals(source, _boundModule))
                                return;

                        if (_boundModule != null)
                                _boundModule.SkillSetChanged -= RefreshSkillSet;

                        _boundModule = source;

                        if (_boundModule != null)
                                _boundModule.SkillSetChanged += RefreshSkillSet;
                        RefreshSkillSet();
                }

                private void RefreshSkillSet()
                {
                        DisposeBindings();
                        var set = _boundModule != null ? _boundModule.CurrentSkillSet : null;
                        _qBinding = new SlotBinding(set != null ? set.QSkill : null, qSlot);
                        _eBinding = new SlotBinding(set != null ? set.ESkill : null, eSlot);
                }

                private void DisposeBindings()
                {
                        _qBinding?.Dispose();
                        _eBinding?.Dispose();
                        _qBinding = null;
                        _eBinding = null;
                }

                private class SlotBinding : IDisposable
                {
                        private readonly SkillActionSO _skill;
                        private readonly HologramSkillSlot _slot;

                        public SlotBinding(SkillActionSO skill, HologramSkillSlot slot)
                        {
                                _skill = skill;
                                _slot = slot;

                                if (_slot == null)
                                        return;

                                _slot.SetSnapshot(_skill == null || _skill.IsCooldown, GetCharge());
                                
                                if (_skill == null)
                                        return;

                                _skill.SkillUsed += OnUsed;
                                _skill.CooldownCompleted += OnReady;
                        }

                        public void RefreshCharge()
                        {
                                if (_slot != null)
                                        _slot.SetCharge(GetCharge());
                        }

                        private float GetCharge() => _skill != null ? Mathf.Clamp01(1f - _skill.NormalizedCooldown) : 0f;

                        private void OnUsed()
                        {
                                if (_slot != null)
                                        _slot.PlayShutdown(_skill.IsCooldown);
                        }

                        private void OnReady()
                        {
                                if (_slot != null)
                                        _slot.PlayStartup();
                        }

                        public void Dispose()
                        {
                                if (ReferenceEquals(_skill, null))
                                        return;

                                _skill.SkillUsed -= OnUsed;
                                _skill.CooldownCompleted -= OnReady;
                        }
                }
        }
}
