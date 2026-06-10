using UnityEngine;

namespace Project.Features.Combat
{
    /// <summary>
    /// Immutable value type that carries all information about a single damage instance.
    /// Passed between CombatSystem → DamageCalculator → IDamageable.
    /// </summary>
    public readonly struct DamageInfo
    {
        /// <summary>Raw damage before resistances.</summary>
        public readonly int Amount;

        /// <summary>Whether this hit was a critical strike.</summary>
        public readonly bool IsCritical;

        /// <summary>The entity ID of the attacker (for EventBus events).</summary>
        public readonly string AttackerId;

        public DamageInfo(int amount, string attackerId, bool isCritical = false)
        {
            Amount     = amount;
            IsCritical = isCritical;
            AttackerId = attackerId;
        }
    }
}
