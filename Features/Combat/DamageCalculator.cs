using UnityEngine;

namespace Project.Features.Combat
{
    /// <summary>
    /// Calculates the final damage amount from a raw attack power value.
    /// </summary>
    public static class DamageCalculator
    {
        private const float CritMultiplier = 1.5f;
        private const float CritChance     = 0.1f;

        /// <summary>
        /// Resolves final damage, applying a critical hit roll.
        /// </summary>
        /// <param name="rawAttackPower">Base attack power before modifiers.</param>
        /// <param name="attackerId">Entity ID of the attacker, carried into the result.</param>
        public static DamageInfo Calculate(int rawAttackPower, string attackerId)
        {
            bool  isCrit    = Random.value < CritChance;
            float mult      = isCrit ? CritMultiplier : 1f;
            int   finalDmg  = Mathf.RoundToInt(rawAttackPower * mult);

            return new DamageInfo(finalDmg, attackerId, isCrit);
        }
    }
}
