using UnityEngine;

namespace Project.Shared
{
    /// <summary>
    /// Defines a contract for entities that can deal damage.
    /// Implemented by PlayerCombatHandler, EnemyController, projectiles, etc.
    /// </summary>
    public interface IAttacker
    {
        /// <summary>The raw attack power of this entity before modifiers.</summary>
        int AttackPower { get; }

        /// <summary>Initiates an attack at the given world-space origin and direction.</summary>
        void PerformAttack(Vector3 origin, Vector3 direction);
    }
}
