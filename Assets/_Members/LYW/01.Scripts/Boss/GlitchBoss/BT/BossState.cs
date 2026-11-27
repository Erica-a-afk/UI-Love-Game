using System;
using Unity.Behavior;

[BlackboardEnum]
public enum BossState
{
	Idle,
	Chase,
	MeleeAttack,
	RangedAttack,
	Death,
	PhaseChange
}
