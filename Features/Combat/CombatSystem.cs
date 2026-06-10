using UnityEngine;
using Project.Shared;

namespace Project.Features.Combat
{
    /// <summary>
    /// Central damage resolver. All attackers route damage through here.
    /// Delegates final calculation to <see cref="DamageCalculator"/>.
    /// </summary>
    public static class CombatSystem
    {
        public static void ApplyDamage(IAttacker attacker, IDamageable target)
        {
            if (target == null || !target.IsAlive) return;

            string attackerId = attacker is IEntity e ? e.EntityId : "unknown";
            DamageInfo info   = DamageCalculator.Calculate(attacker.AttackPower, attackerId);

            target.TakeDamage(info.Amount);

            string label = info.IsCritical ? "CRITICAL" : "Hit";
            Debug.Log($"[Combat] {label} {info.Amount} dmg from {attackerId}");
        }
    }
}
